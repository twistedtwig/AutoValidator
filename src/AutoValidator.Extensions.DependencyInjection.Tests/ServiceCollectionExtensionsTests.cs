using System;
using System.Reflection;
using AutoValidator.Impl;
using AutoValidator.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace AutoValidator.Extensions.DependencyInjection.Tests
{
    [TestFixture]
    public class ServiceCollectionExtensionsTests
    {
        private static ServiceProvider BuildFromAssembly()
        {
            return new ServiceCollection()
                .AddAutoValidator(typeof(JoinTableCommandProfile).Assembly)
                .BuildServiceProvider();
        }

        private static ServiceProvider BuildFromConfiguration()
        {
            return new ServiceCollection()
                .AddAutoValidator(configuration =>
                {
                    configuration.AddProfile<JoinTableCommandProfile>();
                    configuration.Settings.UseCamelCase = true;
                })
                .BuildServiceProvider();
        }

        [Test]
        public void AddAutoValidator_GivenAssembly_RegistersProfilesFromAssembly()
        {
            using var provider = BuildFromAssembly();

            var autoValidation = provider.GetRequiredService<AutoValidation>();

            autoValidation.HasMap(typeof(JoinTableCommand)).ShouldBeTrue();
            Should.NotThrow(() => autoValidation.AssertExpressionsAreValid());
        }

        [Test]
        public void AddAutoValidator_GivenNoAssemblies_ThrowsArgumentException()
        {
            Action action = () => new ServiceCollection().AddAutoValidator(Array.Empty<Assembly>());

            action.ShouldThrow<ArgumentException>();
        }

        [Test]
        public void AddAutoValidator_GivenNullConfiguration_ThrowsArgumentNullException()
        {
            Action action = () => new ServiceCollection().AddAutoValidator((Action<IValidatorConfigurationExpression>)null!);

            action.ShouldThrow<ArgumentNullException>();
        }

        [Test]
        public void AddAutoValidator_GivenAssembly_RegistersSingletonServices()
        {
            using var provider = BuildFromAssembly();

            provider.GetRequiredService<IValidatorFactory>().ShouldBeSameAs(provider.GetRequiredService<IValidatorFactory>());
            provider.GetRequiredService<IConfigurationProvider>().ShouldBeSameAs(provider.GetRequiredService<AutoValidation>());
            provider.GetRequiredService<IClassValidator<JoinTableCommand>>().ShouldBeSameAs(provider.GetRequiredService<IClassValidator<JoinTableCommand>>());
        }

        [Test]
        public void AddAutoValidator_GivenAssembly_RegistersTransientValidator()
        {
            using var provider = BuildFromAssembly();

            provider.GetRequiredService<IValidator>().ShouldNotBeSameAs(provider.GetRequiredService<IValidator>());
        }

        [Test]
        public void AddAutoValidator_GivenCalledTwice_KeepsFirstRegistration()
        {
            var services = new ServiceCollection()
                .AddAutoValidator(typeof(JoinTableCommandProfile).Assembly)
                .AddAutoValidator(configuration => { });
            using var provider = services.BuildServiceProvider();

            provider.GetRequiredService<AutoValidation>().HasMap(typeof(JoinTableCommand)).ShouldBeTrue();
        }

        [Test]
        public void Validate_GivenValidCommand_ReturnsSuccess()
        {
            using var provider = BuildFromAssembly();
            var validator = provider.GetRequiredService<IClassValidator<JoinTableCommand>>();

            var result = validator.Validate(new JoinTableCommand { TableId = Guid.NewGuid(), PlayerName = "Alice", BuyIn = 100m });

            result.Success.ShouldBeTrue();
            result.Errors.ShouldBeEmpty();
        }

        [Test]
        public void Validate_GivenInvalidCommandWithCamelCaseSettings_ReturnsCamelCaseErrors()
        {
            using var provider = BuildFromConfiguration();
            var validator = provider.GetRequiredService<IClassValidator<JoinTableCommand>>();

            var result = validator.Validate(new JoinTableCommand { TableId = Guid.Empty, PlayerName = "Al", BuyIn = 0m });

            result.Success.ShouldBeFalse();
            result.Errors["tableId"].ShouldBe(new[] { "TableId must not be empty" });
            result.Errors["playerName"].ShouldBe(new[] { "PlayerName must be between 3 and 20 characters long" });
            result.Errors["buyIn"].ShouldBe(new[] { "BuyIn should be at least 1" });
        }

        [Test]
        public void GetRequiredService_GivenUnmappedCommand_Throws()
        {
            using var provider = BuildFromAssembly();

            Action action = () => provider.GetRequiredService<IClassValidator<UnmappedCommand>>();

            action.ShouldThrow<ArgumentNullException>().Message.ShouldContain("unmapped model requested");
        }
    }
}
