using System;
using AutoValidator.Impl;
using AutoValidator.Models;
using AutoValidator.Tests.Models;
using Shouldly;
using NUnit.Framework;

namespace AutoValidator.Tests
{
    [TestFixture]
    public class MappingExpressionTests
    {
        private ValidatorSettings _settings;

        [SetUp]
        public void Init()
        {
            _settings = new ValidatorSettings();
        }

        //TEST validate for each prop / expression type
        [Test]
        public void Custom_Mapping_Valid()
        {
            // arrange
            var model = new Model2
            {
                EmailAddress = "jon@test.com",
                Number = 21,
                Category = "dev"
            };

            var expression = new MappingExpression<Model2>();
            expression
                .ForMember(m => m.Category, cat => !string.IsNullOrWhiteSpace(cat))
                .ForMember(m => m.EmailAddress, email => email.Contains("@"))
                .ForMember(m => m.Number, num => num >= 18);

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.ShouldNotBeNull();
            result.Success.ShouldBeTrue();
            result.Errors.Count.ShouldBe(0);
        }

        [Test]
        public void Custom_Mapping_invalid_Email()
        {
            // arrange
            var model = new Model2
            {
                EmailAddress = "jontest.com",
                Number = 21,
                Category = "dev"
            };

            var expression = new MappingExpression<Model2>();
            expression
                .ForMember(m => m.Category, cat => !string.IsNullOrWhiteSpace(cat))
                .ForMember(m => m.EmailAddress, email => email.Contains("@"))
                .ForMember(m => m.Number, num => num >= 18);

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.ShouldNotBeNull();
            result.Success.ShouldBeFalse();
            result.Errors.Count.ShouldBe(1);

            result.Errors.ShouldContainKey("EmailAddress");
            var emailError = result.Errors["EmailAddress"];
            emailError.Count.ShouldBe(1);
            emailError.ShouldContain(e => e == "EmailAddress did not pass validation");
        }

        [Test]
        public void Custom_Mapping_invalid_Email_And_Number()
        {
            // arrange
            var model = new Model2
            {
                EmailAddress = "jontest.com",
                Number = 2,
                Category = "dev"
            };

            var expression = new MappingExpression<Model2>();
            expression
                .ForMember(m => m.Category, cat => !string.IsNullOrWhiteSpace(cat))
                .ForMember(m => m.EmailAddress, email => email.Contains("@"))
                .ForMember(m => m.Number, num => num >= 18);

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.ShouldNotBeNull();
            result.Success.ShouldBeFalse();
            result.Errors.Count.ShouldBe(2);

            result.Errors.ShouldContainKey("EmailAddress");
            var emailErrors = result.Errors["EmailAddress"];
            emailErrors.Count.ShouldBe(1);
            emailErrors.ShouldContain(e => e == "EmailAddress did not pass validation");

            result.Errors.ShouldContainKey("Number");
            var numberErrors = result.Errors["Number"];
            numberErrors.Count.ShouldBe(1);
            numberErrors.ShouldContain(e => e == "Number did not pass validation");
        }

        [Test]
        public void Custom_Mapping_Can_Be_ReUsed()
        {
            // arrange
            var model1 = new Model2
            {
                EmailAddress = "jon@test.com",
                Number = 21,
                Category = "dev"
            };
            
            // arrange
            var model2 = new Model2
            {
                EmailAddress = "jontest.com",
                Number = 2,
                Category = "dev"
            };

            var expression = new MappingExpression<Model2>();
            expression
                .ForMember(m => m.Category, cat => !string.IsNullOrWhiteSpace(cat))
                .ForMember(m => m.EmailAddress, email => email.Contains("@"))
                .ForMember(m => m.Number, num => num >= 18);

            // act
            var result1 = expression.Validate(model1, _settings);
            var result2 = expression.Validate(model2, _settings);
            var result3 = expression.Validate(model1, _settings);

            // assert
            result1.ShouldNotBeNull();
            result1.Success.ShouldBeTrue();
            result1.Errors.Count.ShouldBe(0);

            result2.ShouldNotBeNull();
            result2.Success.ShouldBeFalse();
            result2.Errors.Count.ShouldBe(2);

            result2.Errors.ShouldContainKey("EmailAddress");
            var emailErrors = result2.Errors["EmailAddress"];
            emailErrors.Count.ShouldBe(1);
            emailErrors.ShouldContain(e => e == "EmailAddress did not pass validation");

            result2.Errors.ShouldContainKey("Number");
            var numberErrors = result2.Errors["Number"];
            numberErrors.Count.ShouldBe(1);
            numberErrors.ShouldContain(e => e == "Number did not pass validation");

            result3.ShouldNotBeNull();
            result3.Success.ShouldBeTrue();
            result3.Errors.Count.ShouldBe(0);
        }


        [Test]

        public void MaxLength_Validator_Expression_valid()
        {
            // arrange
            // arrange
            var model = new ModelSimple
            {
                Name = "Jon Hawkins",
            };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.MaxLength(n, 999, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeTrue();
            result.Errors.Count.ShouldBe(0);
        }

        [Test]

        public void MaxLength_Validator_Equal_Length_Expression_valid()
        {
            // arrange
            // arrange
            var model = new ModelSimple
            {
                Name = "123",
            };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.MaxLength(n, 3, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeTrue();
            result.Errors.Count.ShouldBe(0);
        }

        [Test]

        public void MaxLength_Validator_Expression_Invalid()
        {
            // arrange
            // arrange
            var model = new ModelSimple
            {
                Name = "Jon Hawkins",
            };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.MaxLength(n, 3, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Errors.ShouldContainKey("Name");
            var nameErrors = result.Errors["Name"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Name should not be longer than 3");
        }

        [Test]

        public void MaxLength_Validator_Expression_Invalid_custom_error()
        {
            // arrange
            // arrange
            var model = new ModelSimple
            {
                Name = "Jon Hawkins",
            };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.MaxLength(n, 3, "{0} custom error {1} {2}"));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Errors.ShouldContainKey("Name");
            var nameErrors = result.Errors["Name"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "3 custom error Name Jon Hawkins");
        }

        [Test]

        public void MinLength_Validator_Expression_Invalid()
        {
            // arrange
            var model = new ModelSimple
            {
                Name = "Jon Hawkins",
            };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.MinLength(n, 4444, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Errors.ShouldContainKey("Name");
            var nameErrors = result.Errors["Name"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Name must be at least 4444");
        }

        [Test]

        public void MinLength_Validator_Expression_Invalid_custom_error()
        {
            // arrange
            var model = new ModelSimple
            {
                Name = "Jon Hawkins",
            };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.MinLength(n, 4444, "{0} - {1} - {2}"));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Errors.ShouldContainKey("Name");
            var nameErrors = result.Errors["Name"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "4444 - Name - Jon Hawkins");
        }

        [Test]

        public void MinLength_Validator_Expression_EqualValue_is_valid()
        {
            // arrange
            var model = new ModelSimple
            {
                Name = "123",
            };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.MinLength(n, 3, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]

        public void MinLength_Validator_ExpressionGreaterValue_is_valid()
        {
            // arrange
            var model = new ModelSimple
            {
                Name = "123",
            };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.MinLength(n, 2, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]

        public void NotNullOrEmpty_Empty_String_Is_Not_Valid()
        {
            // arrange
            var model = new ModelSimple();

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.NotNullOrEmpty(n, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Errors.ShouldContainKey("Name");
            var nameErrors = result.Errors["Name"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Name can't be null or empty");
        }

        [Test]

        public void NotNullOrEmpty_Empty_String_Is_Not_Valid_Override_Message()
        {
            // arrange
            var model = new ModelSimple();

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.NotNullOrEmpty(n, "Test {0} Test"));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Errors.ShouldContainKey("Name");
            var nameErrors = result.Errors["Name"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Test Name Test");
        }

        [Test]

        public void NotNullOrEmpty_NonEmpty_String_Is_Valid()
        {
            // arrange
            var model = new ModelSimple{ Name = "a" };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.NotNullOrEmpty(n, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]

        public void IsEmailAddress_Invalid_Email_Error()
        {
            // arrange
            var model = new ModelSimple{ Name = "a.com" };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.IsEmailAddress(n, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.ShouldContainKey("Name");
            var nameErrors = result.Errors["Name"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Invalid Email");
        }

        [Test]

        public void IsEmailAddress_Invalid_Email_Error_Custom_Error()
        {
            // arrange
            var model = new ModelSimple { Name = "a.com" };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.IsEmailAddress(n, "{0} != email '{1}'"));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.ShouldContainKey("Name");
            var nameErrors = result.Errors["Name"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Name != email 'a.com'");
        }

        [Test]

        public void IsEmailAddress_With_Valid_Email_Return_True()
        {
            var model = new ModelSimple { Name = "a@a.com" };

            var expression = new MappingExpression<ModelSimple>();
            expression
                .ForMember(m => m.Name, (n, exp) => exp.IsEmailAddress(n, "{0} != email '{1}'"));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]

        public void MinValue_Too_small_Value_Returns_False()
        {
            // arrange
            var model = new Model2 { Number = 10 };
            var expression = new MappingExpression<Model2>();
            expression.ForMember(m => m.Number, (n, exp) => exp.MinValue(n, 11, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.ShouldContainKey("Number");
            var errors = result.Errors["Number"];
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e == "Number should be at least 11");
        }

        [Test]

        public void MinValue_equal_Value_Returns_True()
        {
            // arrange
            var model = new Model2 { Number = 10 };
            var expression = new MappingExpression<Model2>();
            expression.ForMember(m => m.Number, (n, exp) => exp.MinValue(n, 10, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]

        public void MinValue_greater_Value_Returns_True()
        {
            // arrange
            var model = new Model2 { Number = 11 };
            var expression = new MappingExpression<Model2>();
            expression.ForMember(m => m.Number, (n, exp) => exp.MinValue(n, 10, null));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]

        public void MinValue_Too_small_Value_Returns_False_custom_error()
        {
            // arrange
            var model = new Model2 { Number = 10 };
            var expression = new MappingExpression<Model2>();
            expression.ForMember(m => m.Number, (n, exp) => exp.MinValue(n, 11, "Test {0} should be more than {1} {2}"));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.ShouldContainKey("Number");
            var nameErrors = result.Errors["Number"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Test 11 should be more than Number 10");
        }

        [Test]

        public void MinValue_Too_small_Value_Returns_False_custom_error_Settings_Use_CamelCase_observed()
        {
            // arrange
            _settings.UseCamelCase = true;

            var model = new Model2 { Number = 10 };
            var expression = new MappingExpression<Model2>();
            expression.ForMember(m => m.Number, (n, exp) => exp.MinValue(n, 11, "Test {0} should be more than {1} {2}"));

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.ShouldContainKey("number");
            var nameErrors = result.Errors["number"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Test 11 should be more than Number 10");
        }

        [Test]

        public void Custom_Can_Pass_Object_In_To_Be_Validated()
        {
            // arrange
            var model = new Model2
            {
                EmailAddress = "jon@test.com",
                Number = 3,
                Category = "cat1"
            };

            var expression = new MappingExpression<Model2>();
            expression.ForMember(x => x.Number, (num, obj) => num > obj.Category.Length, "{1} {0} should be greater than the length of Category");

            // act
            var result = expression.Validate(model, _settings);

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.ShouldContainKey("Number");
            var nameErrors = result.Errors["Number"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "3 Number should be greater than the length of Category");
        }

    }
}
