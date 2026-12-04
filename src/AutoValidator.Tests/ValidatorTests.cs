using System;
using AutoValidator.Impl;
using AutoValidator.Models;
using AutoValidator.Tests.Models;
using Shouldly;
using NUnit.Framework;

namespace AutoValidator.Tests
{
    public class ValidatorTests
    {
        private Validator _subject;

        [SetUp]
        public void Init()
        {
            _subject = new Validator();
        }

        [Test]
        public void Empty_String_Is_Not_Valid_Email_Address()
        {
            // arrange

            // act
            var result = _subject
                .IsEmailAddress(string.Empty)
                .Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.ShouldContainKey("email");
            var nameErrors = result.Errors["email"];
            nameErrors.Count.ShouldBe(1);
            nameErrors.ShouldContain(e => e == "Invalid Email");
        }


        [Test]
        public void Dot_Com_Is_Valid_Email()
        {
            // arrange

            // act
            var result = _subject
                .IsEmailAddress("test@test.com")
                .Validate();

            // assert
            result.Success.ShouldBeTrue();
            result.Errors.Keys.Count.ShouldBe(0);
        }

        [Test]
        public void Null_String_Is_Not_Valid()
        {
            // arrange

            // act
            var result = _subject.NotNullOrEmpty(null, "test").Validate();

            // assert
            result.Success.ShouldBeFalse();

            result.Errors.ShouldContainKey("test");
            var errors = result.Errors["test"];
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e == "test can't be null or empty");
        }

        [Test]
        public void Empty_String_Is_Not_Valid()
        {
            // arrange

            // act
            var result = _subject.NotNullOrEmpty(string.Empty, "test").Validate();

            // assert
            result.Success.ShouldBeFalse();

            result.Errors.ShouldContainKey("test");
            var errors = result.Errors["test"];
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e == "test can't be null or empty");
        }

        [Test]
        public void White_Space_String_Is_Not_Valid()
        {
            // arrange

            // act
            var result = _subject.NotNullOrEmpty(" ", "test").Validate();

            // assert
            result.Success.ShouldBeFalse();

            result.Errors.ShouldContainKey("test");
            var errors = result.Errors["test"];
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e == "test can't be null or empty");
        }
        
        [Test]
        public void Any_String_Is_Valid()
        {
            // arrange

            // act
            var result = _subject
                .NotNullOrEmpty("123", "test")
                .Validate();

            // assert
            result.Success.ShouldBeTrue();
            result.Errors.Keys.Count.ShouldBe(0);
        }

        [Test]
        public void Two_Errors_Do_Combine()
        {
            // arrange

            // act
            var result = _subject
                .NotNullOrEmpty(" ", "test")
                .MaxLength("123", 2, "short")
                .Validate();

            // assert
            result.Success.ShouldBeFalse();

            result.Errors.ShouldContainKey("test");
            var testErrors = result.Errors["test"];
            testErrors.Count.ShouldBe(1);
            testErrors.ShouldContain(e => e == "test can't be null or empty");

            result.Errors.ShouldContainKey("short");
            var errors = result.Errors["short"];
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e == "short should not be longer than 2");
        }

        [Test]
        public void Too_long_string_Max_Length_String_not_valid()
        {
            // arrange
            
            // act
            var result = _subject.MaxLength("test", 3, "value").Validate();

            // assert
            result.Success.ShouldBeFalse();

            result.Errors.ShouldContainKey("value");
            var errors = result.Errors["value"];
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e == "value should not be longer than 3");
        }

        [Test]
        public void string_Max_Length_String_valid()
        {
            // arrange

            // act
            var result = _subject.MaxLength("test", 4, "value").Validate();

            // assert
            result.Success.ShouldBeTrue();
            result.Errors.Keys.Count.ShouldBe(0);
        }

        [Test]
        public void Too_Short_string_Min_Length_String_Not_Valid()
        {
            // arrange

            // act
            var result = _subject.MinLength("ab", 3, "test").Validate();

            // assert
            result.Success.ShouldBeFalse();

            result.Errors.ShouldContainKey("test");
            var errors = result.Errors["test"];
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e == "test must be at least 3");
        }

        [Test]
        public void Long_String_Min_Length_String_Is_Valid()
        {
            // arrange

            // act
            var result = _subject.MinLength("abc", 3, "test").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void Int_Min_Value_Too_Low_Is_Not_Valid()
        {
            // arrange
            
            // act
            var result = _subject.MinValue(2, 3, "val").Validate();

            // assert
            result.Success.ShouldBeFalse();

            result.Errors.ShouldContainKey("val");
            var errors = result.Errors["val"];
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e == "val should be at least 3");
        }

        [Test]
        public void Int_Min_Value_Equal_To_Min_Is_Valid()
        {
            // arrange

            // act
            var result = _subject.MinValue(3, 3, "val").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void Int_Min_Value_Greater_Than_Min_Is_Valid()
        {
            // arrange

            // act
            var result = _subject.MinValue(4, 3, "val").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void Multiple_Errors_On_A_Property_Show_In_Validation_Error()
        {
            // arrange
            
            // act
            var result = _subject
                .MinLength("text", 5, "Name")
                .MaxLength("text", 3, "Name")
                .MinValue(10, 5, "Age")
                .NotNullOrEmpty("", "Test")
                .Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.ShouldContainKey("Name");
            result.Errors.ShouldContainKey("Test");

            var nameErrors = result.Errors["Name"];
            var testErrors = result.Errors["Test"];

            nameErrors.Count.ShouldBe(2);
            nameErrors.ShouldContain(e => e == "Name must be at least 5");
            nameErrors.ShouldContain(e => e == "Name should not be longer than 3");

            testErrors.Count.ShouldBe(1);
            testErrors.ShouldContain(e => e == "Test can't be null or empty");
        }

        [Test]
        public void Custom_Expression_is_valid()
        {
            // arrange
            
            // act
            var result = _subject.Custom(123, x => x < 500, "myProp", "{0} cust prop failed").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void Custom_Expression_is_not_valid()
        {
            // arrange

            // act
            var result = _subject.Custom(123, x => x < 100, "myProp", "{0} cust prop failed").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors["myProp"].ShouldContain(e => e == "myProp cust prop failed");
        }

        [Test]
        public void Custom_Model1_Expression_is_valid()
        {
            // arrange
            var model = new Model1
            {
                Age = 18,
                Name = "Jon Hawkins"
            };

            // act
            var result = _subject.Custom(model, m => m.Age >= 18 && m.Name.StartsWith("Jon"), "myProp", "{0} cust prop failed").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void Custom_Model1_Expression_is_not_valid()
        {
            // arrange
            var model = new Model1
            {
                Age = 10,
                Name = "Jack Jones"
            };

            // act
            var result = _subject.Custom(model, m => m.Age >= 18 && m.Name.StartsWith("Jon"), "myProp", "{0} cust prop failed").Validate();

            // assert
            result.Success.ShouldBeFalse();
        }

        [Test]
        public void Custom_Model1_Multiple_Expressions_are_valid()
        {
            // arrange
            var model = new Model1
            {
                Age = 18,
                Name = "Jon Hawkins"
            };

            // act
            var result = _subject
                .Custom(model, m => m.Age >= 18, "Age", "must be older than 17")
                .Custom(model, m => m.Age <= 65, "Age", "must be younger than 66")
                .Custom(model, m => !string.IsNullOrWhiteSpace(m.Name), "Name", "{0} should not be null")
                .Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void Email_Test_Can_Display_Incorrect_Email_In_Error_Message()
        {
            // arrange
            var model = new Model2
            {
                EmailAddress = "jon.hawkins"
            };

            // act
            var result = _subject.IsEmailAddress(model.EmailAddress, "Email", "{1} is not a valid email address").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.Keys.ShouldContain("Email");
            result.Errors["Email"].ShouldContain("jon.hawkins is not a valid email address");
        }

        [Test]
        public void IsNotNull_Check_Nullable_Int_Null_Returns_Error()
        {
            // arrange
            var model = new NullableModel
            {
                AreYouHappy = true,
                Model1 = new Model1(),
                EmailAddress = "e",
                Number = null
            };

            // act
            var result = _subject.IsNotNull(model.Number, "Number", "test").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.Keys.ShouldContain("Number");
            result.Errors["Number"].ShouldContain("test");
        }

        [Test]
        public void IsNotNull_Check_Nullable_Int_NotNull_Doesnot_Return_Error()
        {
            // arrange
            var model = new NullableModel
            {
                AreYouHappy = true,
                Model1 = new Model1(),
                EmailAddress = "e",
                Number = 2
            };

            // act
            var result = _subject.IsNotNull(model.Number, "Number", "test").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void IsNotNull_Check_String_Null_Returns_Error()
        {
            // arrange
            var model = new NullableModel
            {
                AreYouHappy = true,
                Model1 = new Model1(),
                EmailAddress = null,
                Number = 2
            };

            // act
            var result = _subject.IsNotNull(model.EmailAddress, "EmailAddress", "teste").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.Keys.ShouldContain("EmailAddress");
            result.Errors["EmailAddress"].ShouldContain("teste");
        }

        [Test]
        public void IsNotNull_Check_String_NotNull_DoesNot_Return_Error()
        {
            // arrange
            var model = new NullableModel
            {
                AreYouHappy = true,
                Model1 = new Model1(),
                EmailAddress = "w",
                Number = 2
            };

            // act
            var result = _subject.IsNotNull(model.EmailAddress, "EmailAddress", "teste").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void IsNotNull_Check_NullObject_Null_Returns_Error()
        {
            // arrange
            var model = new NullableModel
            {
                AreYouHappy = true,
                Model1 = null,
                EmailAddress = "ee",
                Number = 2
            };

            // act
            var result = _subject.IsNotNull(model.Model1, "Model1", "testm").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.Keys.ShouldContain("Model1");
            result.Errors["Model1"].ShouldContain("testm");
        }

        [Test]
        public void IsNotNull_Check_NotNull_Object_DoesNot_Return_Error()
        {
            // arrange
            var model = new NullableModel
            {
                AreYouHappy = true,
                Model1 = new Model1(),
                EmailAddress = "ee",
                Number = 2
            };

            // act
            var result = _subject.IsNotNull(model.Model1, "Model1", "testm").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }


        [Test]
        public void Custom_Expression_Can_Use_Value()
        {
            // arrange
            var model = new Model2
            {
                EmailAddress = "jon.hawkins"
            };

            // act
            var result = _subject.Custom(model.EmailAddress, m => m.Length > 555, "Email", "{1} is not long enough").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.Keys.ShouldContain("Email");
            result.Errors["Email"].ShouldContain("jon.hawkins is not long enough");
        }

        [Test]
        public void Custom_Can_Take_Class_And_Use_Member_Expression_And_Not_Need_Prop_Name_Given()
        {
            // arrange
            var model = new Model2
            {
                EmailAddress = "jon.hawkins"
            };

            // act
            var result = _subject.Custom(model, m => m.EmailAddress, email => email.Length > 555, "{1} is not long enough").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.Keys.ShouldContain("EmailAddress");
            result.Errors["EmailAddress"].ShouldContain("jon.hawkins is not long enough");
        }

        [Test]
        public void Custom_Can_Take_Class_And_Use_Member_Expression_And_Not_Need_Prop_Name_Given_Settings_Use_CamelCase_observed()
        {
            // arrange
            var settings = new ValidatorSettings
            {
                UseCamelCase = true
            };

            var model = new Model2
            {
                EmailAddress = "jon.hawkins"
            };

            _subject = new Validator(settings);

            // act
            var result = _subject.Custom(model, m => m.EmailAddress, email => email.Length > 555, "{1} is not long enough").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.Keys.ShouldContain("emailAddress");
            result.Errors["emailAddress"].ShouldContain("jon.hawkins is not long enough");
        }

        [Test]
        public void Custom_Check_Nullable_Type_WhichIsNotNull_DoesNot_Return_Error()
        {
            // arrange
            var model = new NullableModel
            {
                AreYouHappy = true,
                Model1 = null,
                EmailAddress = "ee",
                Number = 2
            };

            // act
            var result = _subject.Custom(model, m => m.Number, num => num.HasValue, "{1} it is null").Validate();

            // assert
            result.Success.ShouldBeTrue();
        }

        [Test]
        public void Custom_Check_Nullable_Type_WhichIsNull_Does_Return_Error()
        {
            // arrange
            var model = new NullableModel
            {
                AreYouHappy = true,
                Model1 = null,
                EmailAddress = "ee",
                Number = null
            };

            // act
            var result = _subject.Custom(model, m => m.Number, num => num.HasValue, "{0} it is null").Validate();

            // assert
            result.Success.ShouldBeFalse();
            result.Errors.Keys.ShouldContain("Number");
            result.Errors["Number"].ShouldContain("Number it is null");
        }

    }
}
