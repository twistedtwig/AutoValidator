using System;
using AutoValidator.Impl;
using AutoValidator.Tests.Models;
using Shouldly;
using NUnit.Framework;

namespace AutoValidator.Tests
{
    public class ValidatorFactoryTests
    {
        private ValidatorFactory _subject;

        [SetUp]
        public void Init()
        {
            var expression = new ValidatorConfigurationExpression();
            expression.AddProfile<Profile1>();

            _subject = new ValidatorFactory(expression);
        }


        [Test]

        public void Return_A_New_Instance_Each_Time()
        {
            // arrange

            // act
            var v1 = _subject.Create();
            var v2 = _subject.Create();

            // assert
            v1.ShouldNotBeSameAs(v2);
        }

        [Test]

        public void Create_Factory_Will_Return_A_Valid_Factory()
        {
            // arrange
            var model = new Model1
            {
                Age = 23,
                Name = "Jon Hawkins"
            };

            // act
            var validator = _subject.Create<Model1>();

            // assert
            validator.ShouldNotBeNull();
            var validationResult = validator.Validate(model);
            validationResult.ShouldNotBeNull();
            validationResult.Success.ShouldBeTrue();
        }

        [Test]

        public void Unmapped_Model_Will_Throw_Error()
        {
            // arrange
            var model = new Model2
            {
                Category = "cat1",
                EmailAddress = "email@email.com",
                Number = 999
            };

            // act
            Action action = () => _subject.Create<Model2>();

            // assert
            action.ShouldThrow<ArgumentNullException>().Message.ShouldBe("unmapped model requested");
        }
    }
}
