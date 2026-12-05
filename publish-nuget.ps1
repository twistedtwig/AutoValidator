#Requires -Version 7.0
<#
.SYNOPSIS
    Tests, packs and publishes the AutoValidator NuGet packages to nuget.org.

.DESCRIPTION
    Replaces the old TeamCity build. The script:

      1. checks the current commit is pushed (so the published code matches GitHub);
      2. works out the version and checks it is new and higher than what nuget.org already has;
      3. clones the current commit into a temporary folder, so only committed code is packed and no
         Directory.Build.props / Directory.Packages.props from a parent repository (e.g. when this repo
         is a submodule) changes the build;
      4. runs the tests, then packs every package (with .snupkg symbols) into artifacts/nuget/<version>;
      5. asks for confirmation and pushes the packages, in dependency order.

    The API key is never stored. It comes from -ApiKey, else the NUGET_API_KEY environment variable,
    else a hidden prompt. Create one at https://www.nuget.org/account/apikeys with the "Push" scope and
    the glob pattern "AutoValidator*".

.PARAMETER Version
    Package version, e.g. 1.0.1. Defaults to the <Version> in src/AutoValidator/AutoValidator.csproj.

.PARAMETER ApiKey
    nuget.org API key. Prefer the NUGET_API_KEY environment variable or the prompt, so the key does
    not end up in your shell history.

.PARAMETER Source
    Package source to push to. Defaults to nuget.org. The published-version checks only run for nuget.org.

.PARAMETER PackOnly
    Test and pack, but do not push. Useful to inspect the packages first.

.PARAMETER SkipTests
    Do not run the tests before packing.

.PARAMETER AllowUnpushed
    Publish even though the current commit is not on any remote branch.

.PARAMETER Tag
    After a successful push, create the git tag build-<version> on the published commit (locally; push it
    yourself with: git push origin build-<version>).

.PARAMETER Yes
    Do not ask for confirmation before pushing.

.EXAMPLE
    ./publish-nuget.ps1 -PackOnly
    Runs the tests and builds the packages into artifacts/nuget/<version> without publishing.

.EXAMPLE
    $env:NUGET_API_KEY = '<key>'; ./publish-nuget.ps1 -Version 1.0.1 -Tag
    Publishes version 1.0.1 and tags the commit.
#>
[CmdletBinding()]
param(
    [string] $Version,
    [string] $ApiKey,
    [string] $Source = 'https://api.nuget.org/v3/index.json',
    [switch] $PackOnly,
    [switch] $SkipTests,
    [switch] $AllowUnpushed,
    [switch] $Tag,
    [switch] $Yes
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

# ----- Repository settings ------------------------------------------------------------------------
$RepositoryName = 'AutoValidator'
# In dependency order: a package is pushed after the packages it depends on.
$Packages = @(
    @{ Id = 'AutoValidator'; Project = 'src/AutoValidator/AutoValidator.csproj' }
    @{ Id = 'AutoValidator.Extensions.DependencyInjection'; Project = 'src/AutoValidator.Extensions.DependencyInjection/AutoValidator.Extensions.DependencyInjection.csproj' }
)
$TestTarget = 'src/AutoValidator.slnx'
# Matches the tags the old TeamCity build created (build-0.0.1.100, ...).
$TagPrefix = 'build-'
# --------------------------------------------------------------------------------------------------

$NuGetOrgSource = 'https://api.nuget.org/v3/index.json'
$VersionPattern = '^\d+\.\d+\.\d+(\.\d+)?(-[0-9A-Za-z][0-9A-Za-z.-]*)?$'

function Write-Step([string] $Message) {
    Write-Host ''
    Write-Host "==> $Message" -ForegroundColor Cyan
}

function Invoke-Tool([string] $File, [string[]] $Arguments) {
    & $File @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "'$File $($Arguments -join ' ')' failed with exit code $LASTEXITCODE."
    }
}

function Get-GitOutput([string[]] $Arguments) {
    $output = & git -C $PSScriptRoot @Arguments 2>$null
    if ($LASTEXITCODE -ne 0) {
        throw "'git $($Arguments -join ' ')' failed with exit code $LASTEXITCODE."
    }
    return $output
}

# Compares NuGet versions: numeric parts first, then a release beats a pre-release of the same number.
function Compare-PackageVersion([string] $Left, [string] $Right) {
    function Split-Version([string] $Value) {
        $parts = $Value.Split('+')[0].Split('-', 2)
        $numbers = @($parts[0].Split('.') | ForEach-Object { [long] $_ })
        while ($numbers.Count -lt 4) { $numbers += 0 }
        return @{ Numbers = $numbers; PreRelease = if ($parts.Count -gt 1) { $parts[1] } else { '' } }
    }

    $a = Split-Version $Left
    $b = Split-Version $Right
    for ($index = 0; $index -lt 4; $index++) {
        if ($a.Numbers[$index] -ne $b.Numbers[$index]) {
            return [Math]::Sign($a.Numbers[$index] - $b.Numbers[$index])
        }
    }

    if ($a.PreRelease -eq $b.PreRelease) { return 0 }
    if ($a.PreRelease -eq '') { return 1 }
    if ($b.PreRelease -eq '') { return -1 }
    return [Math]::Sign([string]::CompareOrdinal($a.PreRelease, $b.PreRelease))
}

function Get-PublishedVersions([string] $PackageId) {
    $url = "https://api.nuget.org/v3-flatcontainer/$($PackageId.ToLowerInvariant())/index.json"
    try {
        return @((Invoke-RestMethod -Uri $url -TimeoutSec 30).versions)
    }
    catch {
        if ($_.Exception.Response -and [int] $_.Exception.Response.StatusCode -eq 404) {
            return @()
        }
        throw "Could not read the published versions of $PackageId from nuget.org: $($_.Exception.Message)"
    }
}

function Get-NextPatchVersion([string] $Value) {
    $numbers = @($Value.Split('-')[0].Split('.') | ForEach-Object { [long] $_ })
    $numbers[$numbers.Count - 1]++
    return $numbers -join '.'
}

$workFolder = $null
try {
    foreach ($tool in 'git', 'dotnet') {
        if (-not (Get-Command $tool -ErrorAction SilentlyContinue)) {
            throw "$tool was not found on the PATH."
        }
    }

    # ----- Commit -----
    Write-Step 'Checking the commit'
    $commit = (Get-GitOutput @('rev-parse', 'HEAD')).Trim()
    $branch = (Get-GitOutput @('rev-parse', '--abbrev-ref', 'HEAD')).Trim()
    Write-Host "Commit $commit on $branch"

    if (Get-GitOutput @('status', '--porcelain')) {
        Write-Warning 'There are uncommitted changes. They will NOT be published; only the commit above is packed.'
    }

    & git -C $PSScriptRoot fetch --quiet 2>$null
    if ($LASTEXITCODE -ne 0) {
        Write-Warning 'git fetch failed; the "is it pushed" check uses what this clone last saw of the remote.'
    }

    $remoteBranches = Get-GitOutput @('branch', '--remotes', '--contains', $commit)
    if (-not $remoteBranches) {
        if (-not $AllowUnpushed) {
            throw "Commit $commit is not on any remote branch. Push it first, so the published packages match the source on GitHub, or pass -AllowUnpushed."
        }

        Write-Warning "Commit $commit is not on any remote branch (allowed by -AllowUnpushed)."
    }

    # ----- Version -----
    Write-Step 'Choosing the version'
    if (-not $Version) {
        [xml] $projectXml = Get-Content -Raw (Join-Path $PSScriptRoot $Packages[0].Project)
        $Version = @($projectXml.Project.PropertyGroup | ForEach-Object { $_.SelectSingleNode('Version') } | Where-Object { $_ })[0].InnerText
        Write-Host "Using <Version> $Version from $($Packages[0].Project)"
    }

    if ($Version -notmatch $VersionPattern) {
        throw "'$Version' is not a valid package version (expected e.g. 1.2.3, 1.2.3.4 or 1.2.3-beta.1)."
    }

    $packagesToPush = @()
    if ($Source -eq $NuGetOrgSource) {
        foreach ($package in $Packages) {
            $published = Get-PublishedVersions $package.Id
            if ($published -contains $Version) {
                Write-Warning "$($package.Id) $Version is already on nuget.org; it will be skipped. That is expected when re-running after a publish that failed part-way; otherwise choose a new version."
                continue
            }

            $latest = $null
            foreach ($candidate in $published) {
                if ($null -eq $latest -or (Compare-PackageVersion $candidate $latest) -gt 0) {
                    $latest = $candidate
                }
            }

            if ($latest -and (Compare-PackageVersion $Version $latest) -le 0) {
                throw "$($package.Id) is already at $latest on nuget.org, so $Version would not be picked up as an update. Use a higher version, e.g. -Version $(Get-NextPatchVersion $latest)."
            }

            Write-Host "$($package.Id): $(if ($latest) { "latest on nuget.org is $latest" } else { 'not on nuget.org yet' })"
            $packagesToPush += $package
        }

        if ($packagesToPush.Count -eq 0) {
            throw "Every package is already published at $Version. Choose a new version with -Version."
        }
    }
    else {
        $packagesToPush = $Packages
    }

    Write-Host "Version: $Version" -ForegroundColor Green

    # ----- Clean copy of the commit -----
    Write-Step 'Cloning the commit into a temporary folder'
    $workFolder = Join-Path ([IO.Path]::GetTempPath()) "publish-$($RepositoryName.ToLowerInvariant())-$($commit.Substring(0, 8))-$([Guid]::NewGuid().ToString('N').Substring(0, 6))"
    Invoke-Tool 'git' @('clone', '--quiet', '--no-checkout', $PSScriptRoot, $workFolder)
    Invoke-Tool 'git' @('-C', $workFolder, 'checkout', '--quiet', $commit)
    Write-Host $workFolder

    # ----- Test -----
    if ($SkipTests) {
        Write-Warning 'Skipping the tests (-SkipTests).'
    }
    else {
        Write-Step 'Running the tests'
        Invoke-Tool 'dotnet' @('test', (Join-Path $workFolder $TestTarget), '--configuration', 'Release')
    }

    # ----- Pack -----
    Write-Step 'Packing'
    $outputFolder = Join-Path $PSScriptRoot "artifacts/nuget/$Version"
    if (Test-Path $outputFolder) {
        Remove-Item -Recurse -Force $outputFolder
    }

    New-Item -ItemType Directory -Force $outputFolder | Out-Null
    foreach ($package in $Packages) {
        Invoke-Tool 'dotnet' @(
            'pack', (Join-Path $workFolder $package.Project),
            '--configuration', 'Release',
            '--output', $outputFolder,
            "-p:Version=$Version",
            "-p:RepositoryCommit=$commit",
            '-p:ContinuousIntegrationBuild=true',
            '-p:IncludeSymbols=true',
            '-p:SymbolPackageFormat=snupkg')
    }

    Write-Host ''
    Get-ChildItem $outputFolder | ForEach-Object { Write-Host "  $($_.Name)" }

    if ($PackOnly) {
        Write-Step "Done (-PackOnly). The packages are in $outputFolder"
        return
    }

    # ----- Push -----
    Write-Step "Publishing to $Source"
    if (-not $ApiKey) {
        $ApiKey = $env:NUGET_API_KEY
    }

    if (-not $ApiKey) {
        $secureKey = Read-Host -AsSecureString 'NuGet API key (input hidden)'
        $ApiKey = [System.Net.NetworkCredential]::new('', $secureKey).Password
    }

    if (-not $ApiKey) {
        throw 'No API key was given.'
    }

    $names = ($packagesToPush | ForEach-Object { $_.Id }) -join ', '
    if (-not $Yes) {
        $answer = Read-Host "Publish $names $Version to ${Source}? Packages cannot be deleted from nuget.org, only unlisted. [y/N]"
        if ($answer -notmatch '^(y|yes)$') {
            Write-Host 'Not published. The packages are still in' $outputFolder
            return
        }
    }

    $pushed = @()
    foreach ($package in $packagesToPush) {
        $packageFile = Join-Path $outputFolder "$($package.Id).$Version.nupkg"
        if (-not (Test-Path $packageFile)) {
            throw "Expected package $packageFile was not created."
        }

        Write-Host "Pushing $($package.Id) $Version"
        # The symbols package (.snupkg) next to it is pushed automatically.
        & dotnet nuget push $packageFile --api-key $ApiKey --source $Source --skip-duplicate
        if ($LASTEXITCODE -ne 0) {
            $publishedSoFar = if ($pushed.Count -gt 0) { "Already published: $($pushed -join ', ')." } else { 'Nothing was published.' }
            throw "Pushing $($package.Id) failed with exit code $LASTEXITCODE (see the error above, e.g. an expired API key). $publishedSoFar Fix the problem and run the script again with the same version; packages already published are skipped."
        }

        $pushed += $package.Id
    }

    if ($Tag) {
        $tagName = "$TagPrefix$Version"
        Invoke-Tool 'git' @('-C', $PSScriptRoot, 'tag', '--annotate', $tagName, $commit, '--message', "$RepositoryName $Version")
        Write-Host "Created tag $tagName. Push it with: git push origin $tagName"
    }

    Write-Step 'Published'
    if ($Source -eq $NuGetOrgSource) {
        foreach ($package in $packagesToPush) {
            Write-Host "  https://www.nuget.org/packages/$($package.Id)/$Version"
        }

        Write-Host 'nuget.org validates and indexes new packages, which usually takes a few minutes.'
    }
}
finally {
    if ($workFolder -and (Test-Path $workFolder)) {
        Remove-Item -Recurse -Force $workFolder -ErrorAction SilentlyContinue
    }
}
