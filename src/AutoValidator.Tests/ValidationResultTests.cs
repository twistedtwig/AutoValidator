using System;
using System.Collections.Generic;
using System.Text.Json;
using AutoValidator.Impl;
using AutoValidator.Models;
using NUnit.Framework;
using Shouldly;

namespace AutoValidator.Tests
{
    [TestFixture]
    public class ValidationResultTests
    {
        [Test]
        public void Constructor_GivenNoArguments_IsSuccessfulWithNoErrors()
        {
            var result = new ValidationResult();

            result.Success.ShouldBeTrue();
            result.Errors.ShouldBeEmpty();
        }

        [Test]
        public void Failure_GivenPropertyAndMessage_ReturnsFailedResultWithError()
        {
            var result = ValidationResult.Failure("TableId", "Table not found");

            result.Success.ShouldBeFalse();
            result.Errors["TableId"].ShouldBe(new[] { "Table not found" });
        }

        [Test]
        public void AddError_GivenSuccessfulResult_MarksResultFailed()
        {
            var result = new ValidationResult();

            result.AddError("Name", "Name is required");

            result.Success.ShouldBeFalse();
        }

        [Test]
        public void Errors_GivenNull_IsReplacedWithEmptyDictionary()
        {
            var result = new ValidationResult { Errors = null };

            result.Errors.ShouldNotBeNull();
            result.Errors.ShouldBeEmpty();
        }

        [Test]
        public void Merge_GivenTwoFailures_CombinesErrorsAndFails()
        {
            var result = ValidationResult.Failure("Name", "first");
            var other = ValidationResult.Failure("Name", "second");
            other.AddError("Seats", "too many");

            var merged = result.Merge(other);

            merged.ShouldBeSameAs(result);
            merged.Success.ShouldBeFalse();
            merged.Errors["Name"].ShouldBe(new[] { "first", "second" });
            merged.Errors["Seats"].ShouldBe(new[] { "too many" });
        }

        [TestCase(true, true, true)]
        [TestCase(true, false, false)]
        [TestCase(false, true, false)]
        public void Merge_GivenSuccessFlags_ReturnsCombinedSuccess(bool first, bool second, bool expected)
        {
            var result = new ValidationResult { Success = first };

            result.Merge(new ValidationResult { Success = second }).Success.ShouldBe(expected);
        }

        [Test]
        public void Merge_GivenNull_ThrowsArgumentNullException()
        {
            Action action = () => new ValidationResult().Merge(null);

            action.ShouldThrow<ArgumentNullException>();
        }

        [Test]
        public void Serialize_GivenCamelCaseSettings_WritesOnlySuccessAndErrors()
        {
            var result = new ValidationResult(new ValidatorSettings { UseCamelCase = true });
            result.AddError("PlayerName", "PlayerName is required");

            var json = JsonSerializer.Serialize(result);

            json.ShouldBe("{\"Success\":false,\"Errors\":{\"playerName\":[\"PlayerName is required\"]}}");
        }

        [Test]
        public void Serialize_GivenWebDefaults_WritesCamelCasePropertyNames()
        {
            var json = JsonSerializer.Serialize(ValidationResult.Failure("name", "required"), new JsonSerializerOptions(JsonSerializerDefaults.Web));

            json.ShouldBe("{\"success\":false,\"errors\":{\"name\":[\"required\"]}}");
        }

        [Test]
        public void Deserialize_GivenJson_RoundTripsResult()
        {
            var json = "{\"success\":false,\"errors\":{\"name\":[\"required\",\"too short\"]}}";

            var result = JsonSerializer.Deserialize<ValidationResult>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));

            result.ShouldNotBeNull();
            result.Success.ShouldBeFalse();
            result.Errors["name"].ShouldBe(new List<string> { "required", "too short" });
        }

        [Test]
        public void Validate_GivenValidatorUsedAfterValidate_DoesNotChangeEarlierResult()
        {
            var validator = new Validator();
            var first = validator.NotNullOrEmpty("", "Name").Validate();

            validator.NotNullOrEmpty("", "Name");

            first.Errors["Name"].Count.ShouldBe(1);
        }
    }
}
