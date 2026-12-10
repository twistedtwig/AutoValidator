# AutoValidator

## GOAL

AutoValidator's aim is to create a simple, fluent and intuitive framework to validate data and models in your dotnet applications. Simply put; an application would validate some data and get a result object. That object would state success or failure and detail the failing data.

There are two basic ways to validate data:

 * Simply call validate on each item of data as you need to.
 * Define a validation schema for a model, then call validate on an instance of that model. (preferred approach)

The validation schema process is heavily guided by [AutoMapper](https://github.com/AutoMapper/AutoMapper).

## Supported frameworks

| Package | Targets |
| --- | --- |
| `AutoValidator` | `net10.0`, `netstandard2.0` |
| `AutoValidator.Extensions.DependencyInjection` | `net10.0` |

Nullable reference type annotations are enabled.

## Install

From NuGet:

```
dotnet add package AutoValidator
dotnet add package AutoValidator.Extensions.DependencyInjection
```

Or as a project reference (e.g. when used as a git submodule):

```xml
<ProjectReference Include="external/AutoValidator/src/AutoValidator/AutoValidator.csproj" />
<ProjectReference Include="external/AutoValidator/src/AutoValidator.Extensions.DependencyInjection/AutoValidator.Extensions.DependencyInjection.csproj" />
```

## Quick start

Define a profile for each model you want to validate. Every public property needs a rule (use `Ignore()` for properties that need no validation) if you want `AssertExpressionsAreValid()` to pass.

```c#
using AutoValidator.Impl;

public record CreateTableCommand(Guid TableId, string Name, int Seats, decimal BigBlind, string HostEmail);

public class CreateTableCommandProfile : ClassValidationProfile
{
    public CreateTableCommandProfile()
    {
        CreateMap<CreateTableCommand>()
            .ForMember(command => command.TableId, (tableId, validator) => validator.IsNotEmpty(tableId, null))
            .ForMember(command => command.Name, (name, validator) => validator.LengthBetween(name, 3, 30, null))
            .ForMember(command => command.Seats, (seats, validator) => validator.MinValue(seats, 2, null))
            .ForMember(command => command.Seats, (seats, validator) => validator.MaxValue(seats, 10, "{1} must be {0} or fewer"))
            .ForMember(command => command.BigBlind, (bigBlind, validator) => validator.MinValue(bigBlind, 0.02m, null))
            .ForMember(command => command.HostEmail, (email, validator) => validator.IsEmailAddress(email, null));
    }
}
```

Rules are expression trees, so the optional `message` argument must be passed explicitly (`null` uses the default message). Each `ForMember` holds one validator call; add several `ForMember` lines for the same property to combine rules.

Without dependency injection:

```c#
using AutoValidator.Impl;

var autoValidation = new AutoValidation(configuration =>
{
    configuration.AddProfile<CreateTableCommandProfile>();
    configuration.Settings.UseCamelCase = true;
});
autoValidation.AssertExpressionsAreValid();

var factory = autoValidation.CreateFactory();
var validator = factory.Create<CreateTableCommand>();

ValidationResult result = validator.Validate(command);
```

You only need one instance of `AutoValidation` and its factory. Validators created by the factory are stateless and safe to share between threads.

## Dependency injection

```c#
using Microsoft.Extensions.DependencyInjection;

// scan assemblies for ClassValidationProfile subclasses
services.AddAutoValidator(typeof(CreateTableCommandProfile).Assembly);

// or configure explicitly
services.AddAutoValidator(configuration =>
{
    configuration.AddProfiles(typeof(CreateTableCommandProfile).Assembly);
    configuration.Settings.UseCamelCase = true;
});
```

This registers:

| Service | Lifetime |
| --- | --- |
| `AutoValidation`, `IConfigurationProvider` | Singleton |
| `IValidatorFactory` | Singleton |
| `IClassValidator<T>` (open generic, resolved via the factory) | Singleton |
| `IValidator` (ad hoc fluent validator) | Transient |

```c#
public class CreateTableHandler(IClassValidator<CreateTableCommand> validator)
{
    public ValidationResult Handle(CreateTableCommand command) => validator.Validate(command);
}
```

Resolving `IClassValidator<T>` for a type without a profile mapping throws. Call `IConfigurationProvider.AssertExpressionsAreValid()` at startup (or in a test) to catch missing or duplicate mappings early.

See `Examples/ConsoleExample` for a runnable example.

## Validators

Available on `IValidatorExpression` (profiles) and `IValidator` (ad hoc, which takes an extra `propName` argument):

| Validator | Passes when | Default message |
| --- | --- | --- |
| `Ignore()` | always | |
| `IsNotNull(object?, message)` | value is not null | `{0} Is Null` |
| `NotNullOrEmpty(string?, message)` | string is not null or whitespace | `{0} can't be null or empty` |
| `MinLength(string?, int min, message)` | length >= min | `{1} must be at least {0}` |
| `MaxLength(string?, int max, message)` | length <= max | `{1} should not be longer than {0}` |
| `LengthBetween(string?, int min, int max, message)` | min <= length <= max | `{2} must be between {0} and {1} characters long` |
| `IsEmailAddress(string?, message)` | valid email address | `Invalid Email` |
| `IsNotEmpty(Guid / Guid?, message)` | not null and not `Guid.Empty` | `{0} must not be empty` |
| `MinValue(int / long / decimal, min, message)` | value >= min | `{1} should be at least {0}` |
| `MaxValue(int / long / decimal, max, message)` | value <= max | `{1} should not be greater than {0}` |
| `ValueBetween(int, min, max, message)` | min <= value <= max | `{2} must be between {0} and {1}` |
| `TrimmedLengthBetween(string?, int min, int max, message)` | min <= trimmed length <= max (`null` counts as empty) | `{2} must be between {0} and {1} characters long, not counting leading and trailing spaces` |
| `IsDefined(enum, message)` | value is one of the enum's defined values | `{0} is not a valid value` |

String-length validators fail for `null` strings.

For optional values, the `IsNullOr...` validators pass when the value is `null` and otherwise check it:

| Validator | Passes when | Default message |
| --- | --- | --- |
| `IsNullOrNotEmpty(Guid?, message)` | null, or not `Guid.Empty` | `{0} must be left out or not be empty` |
| `IsNullOrMaxLength(string?, int max, message)` | null, or length <= max | `{1} should not be longer than {0}` |
| `IsNullOrValueBetween(int?, min, max, message)` | null, or min <= value <= max | `{2} must be left out or be between {0} and {1}` |
| `IsNullOrMinValue(int? / long?, min, message)` | null, or value >= min | `{1} must be left out or be at least {0}` |
| `IsNullOrDefined(enum?, message)` | null, or one of the enum's defined values | `{0} is not a valid value` |

Message format arguments are the validator's parameters (excluding the value and message), then the property name, then the value. For example with `LengthBetween`: `{0}` = min, `{1}` = max, `{2}` = property name, `{3}` = value. The message may also be built in place, for example as an interpolated string.

Custom rules take a predicate and an optional message where `{0}` is the property name and `{1}` the value:

```c#
CreateMap<Model>()
    .ForMember(model => model.Number, number => number % 2 == 0, "{0} must be even, got {1}")
    .ForMember(model => model.Number, (number, model) => number > model.Category.Length);
```

### Ad hoc validation

```c#
var result = new Validator()
    .IsNotEmpty(command.PlayerId, "playerId")
    .MaxValue(command.Chips, 100_000L, "chips")
    .IsEmailAddress(command.Email, "email")
    .Validate();
```

## ValidationResult

```c#
public class ValidationResult
{
    public bool Success { get; set; }
    public Dictionary<string, List<string>> Errors { get; set; }

    public static ValidationResult SuccessResult { get; }
    public static ValidationResult Failure(string property, string message);
    public void AddError(string propName, string errorMessage);
    public ValidationResult Merge(ValidationResult other);
}
```

It serialises cleanly with System.Text.Json; only `Success` and `Errors` are written:

```json
{
  "success": false,
  "errors": {
    "tableId": [ "TableId must not be empty" ],
    "seats": [ "Seats must be 10 or fewer" ]
  }
}
```

Error keys are camelCased when `Settings.UseCamelCase` is true; messages keep the property name as declared.

### Settings

 1) `UseCamelCase` - camelCase the property names used as error keys (default is false).

For further information see the [wiki](https://github.com/twistedtwig/AutoValidator/wiki).

## Building

```
cd src
dotnet build -p:NuGetAudit=false
dotnet test -p:NuGetAudit=false
```

## Publishing to nuget.org

`publish-nuget.ps1` (PowerShell 7+, at the repository root) publishes `AutoValidator` and `AutoValidator.Extensions.DependencyInjection` together, at the same version:

```powershell
./publish-nuget.ps1 -PackOnly              # test and pack into artifacts/nuget/<version>, no publishing
./publish-nuget.ps1                        # publish the <Version> from AutoValidator.csproj
./publish-nuget.ps1 -Version 1.0.1 -Tag    # publish 1.0.1 and tag the commit build-1.0.1
```

It packs the current **commit** (cloned into a temporary folder), so uncommitted changes are never published. It stops if:
- the commit has not been pushed (override with `-AllowUnpushed`);
- the version already exists on nuget.org;
- the version is not higher than the latest one there.

It runs the tests, packs with symbols (`.snupkg`), asks for confirmation, then pushes. If a push fails part-way, run it again with the same version: packages already on nuget.org are skipped.

**API key:** create one at https://www.nuget.org/account/apikeys with the **Push** scope and the glob pattern `AutoValidator*`. The script reads it from `-ApiKey`, else the `NUGET_API_KEY` environment variable, else a hidden prompt, and never stores it.

## TODO
 - [x] object validation does not always deal with custom expressions for the format string
 - [x] test error message override in classValidator, regular string validator and regular fluent validator
 - [x] have a way of setting some values in the validator initial setup (`Settings`, DI configuration overload)
 - [x] add more IValidatorExpression functions (Guid, length range, numeric min/max)
 - [ ] include all properties in validation result regardless of error or not
 - [ ] an extension method that turns the result into an extension of the original object
 - [ ] validating lists of simple types
 - [ ] add option to pass in a validationSpec object (TV) as well as the object to be validated, so the params used can change dynamically during execution
 - [ ] allow a dynamic object to be used for validationSpec instead of TV, only apply that rule if a property has a value
 - [ ] add use mapping expression to the IClassValidator so that it will know to check for other mapping expressions to validate that object
 - [ ] validating single child property (add mapping expression collection object, that will recursively get all child mappings)
 - [ ] validating child property lists
 - [ ] regular validator could make prop name optional; if not given could just return general errors
 - [ ] allow more than one validator call per `ForMember` expression
