using System;
using AutoValidator.Impl;
using AutoValidator.Models;
using AutoValidator.Tests.Models;
using NUnit.Framework;
using Shouldly;

namespace AutoValidator.Tests
{
    [TestFixture]
    [SetCulture("en-GB")]
    public class CommonInputValidatorTests
    {
        private static readonly Guid KnownGuid = Guid.Parse("6f9619ff-8b86-d011-b42d-00cf4fc964ff");

        [Test]
        public void IsNotEmpty_GivenEmptyGuid_ReturnsDefaultError()
        {
            var result = new Validator().IsNotEmpty(Guid.Empty, "Id").Validate();

            result.Success.ShouldBeFalse();
            result.Errors["Id"].ShouldBe(new[] { "Id must not be empty" });
        }

        [Test]
        public void IsNotEmpty_GivenGuid_ReturnsSuccess()
        {
            new Validator().IsNotEmpty(KnownGuid, "Id").Validate().Success.ShouldBeTrue();
        }

        [TestCase(null, false)]
        [TestCase("00000000-0000-0000-0000-000000000000", false)]
        [TestCase("6f9619ff-8b86-d011-b42d-00cf4fc964ff", true)]
        public void IsNotEmpty_GivenNullableGuid_ReturnsExpectedSuccess(string value, bool expected)
        {
            Guid? guid = value == null ? null : Guid.Parse(value);

            new Validator().IsNotEmpty(guid, "ParentId").Validate().Success.ShouldBe(expected);
        }

        [TestCase(null, false)]
        [TestCase("ab", false)]
        [TestCase("abc", true)]
        [TestCase("abcde", true)]
        [TestCase("abcdef", false)]
        public void LengthBetween_GivenText_ReturnsExpectedSuccess(string text, bool expected)
        {
            new Validator().LengthBetween(text, 3, 5, "Name").Validate().Success.ShouldBe(expected);
        }

        [Test]
        public void LengthBetween_GivenTooShortText_ReturnsDefaultError()
        {
            var result = new Validator().LengthBetween("ab", 3, 5, "Name").Validate();

            result.Errors["Name"].ShouldBe(new[] { "Name must be between 3 and 5 characters long" });
        }

        [TestCase(1, true)]
        [TestCase(10, true)]
        [TestCase(11, false)]
        public void MaxValue_GivenInt_ReturnsExpectedSuccess(int value, bool expected)
        {
            new Validator().MaxValue(value, 10, "Seats").Validate().Success.ShouldBe(expected);
        }

        [TestCase(4999999999L, false)]
        [TestCase(5000000000L, true)]
        public void MinValue_GivenLong_ReturnsExpectedSuccess(long value, bool expected)
        {
            new Validator().MinValue(value, 5000000000L, "Chips").Validate().Success.ShouldBe(expected);
        }

        [TestCase(5000000000L, true)]
        [TestCase(5000000001L, false)]
        public void MaxValue_GivenLong_ReturnsExpectedSuccess(long value, bool expected)
        {
            new Validator().MaxValue(value, 5000000000L, "Chips").Validate().Success.ShouldBe(expected);
        }

        [TestCase("0.49", false)]
        [TestCase("0.50", true)]
        public void MinValue_GivenDecimal_ReturnsExpectedSuccess(string value, bool expected)
        {
            new Validator().MinValue(decimal.Parse(value), 0.5m, "Stake").Validate().Success.ShouldBe(expected);
        }

        [TestCase("100.00", true)]
        [TestCase("100.01", false)]
        public void MaxValue_GivenDecimal_ReturnsExpectedSuccess(string value, bool expected)
        {
            new Validator().MaxValue(decimal.Parse(value), 100m, "Stake").Validate().Success.ShouldBe(expected);
        }

        [Test]
        public void MaxValue_GivenDecimalTooLarge_ReturnsDefaultError()
        {
            var result = new Validator().MaxValue(100.5m, 100m, "Stake").Validate();

            result.Errors["Stake"].ShouldBe(new[] { "Stake should not be greater than 100" });
        }

        [Test]
        public void Validate_GivenProfileRulesAndValidCommand_ReturnsSuccess()
        {
            var command = new CommandModel { Id = KnownGuid, ParentId = KnownGuid, Name = "Table 1", Seats = 6, Chips = 1000, Stake = 2.5m };

            var result = CreateExpression().Validate(command, new ValidatorSettings());

            result.Success.ShouldBeTrue();
            result.Errors.ShouldBeEmpty();
        }

        [Test]
        public void Validate_GivenProfileRulesAndInvalidCommand_ReturnsAllErrors()
        {
            var command = new CommandModel { Id = Guid.Empty, ParentId = null, Name = "T", Seats = 11, Chips = 0, Stake = 0.1m };

            var result = CreateExpression().Validate(command, new ValidatorSettings { UseCamelCase = true });

            result.Success.ShouldBeFalse();
            result.Errors["id"].ShouldBe(new[] { "Id must not be empty" });
            result.Errors["parentId"].ShouldBe(new[] { "ParentId must not be empty" });
            result.Errors["name"].ShouldBe(new[] { "Name must be between 3 and 20 characters long" });
            result.Errors["seats"].ShouldBe(new[] { "Seats should not be greater than 10" });
            result.Errors["chips"].ShouldBe(new[] { "Chips should be at least 1" });
            result.Errors["stake"].ShouldBe(new[] { "Stake should be at least 0.5" });
        }

        [Test]
        public void Validate_GivenCustomMessageOnNewValidator_UsesCustomMessage()
        {
            var expression = new MappingExpression<CommandModel>();
            expression.ForMember(command => command.Name, (name, validator) => validator.LengthBetween(name, 3, 20, "{2} needs {0}-{1} chars, got '{3}'"));

            var result = expression.Validate(new CommandModel { Name = "T" }, new ValidatorSettings());

            result.Errors["Name"].ShouldBe(new[] { "Name needs 3-20 chars, got 'T'" });
        }

        private static MappingExpression<CommandModel> CreateExpression()
        {
            var expression = new MappingExpression<CommandModel>();
            expression
                .ForMember(command => command.Id, (id, validator) => validator.IsNotEmpty(id, null))
                .ForMember(command => command.ParentId, (parentId, validator) => validator.IsNotEmpty(parentId, null))
                .ForMember(command => command.Name, (name, validator) => validator.LengthBetween(name, 3, 20, null))
                .ForMember(command => command.Seats, (seats, validator) => validator.MaxValue(seats, 10, null))
                .ForMember(command => command.Chips, (chips, validator) => validator.MinValue(chips, 1, null))
                .ForMember(command => command.Stake, (stake, validator) => validator.MinValue(stake, 0.5m, null));
            return expression;
        }
    }
}
