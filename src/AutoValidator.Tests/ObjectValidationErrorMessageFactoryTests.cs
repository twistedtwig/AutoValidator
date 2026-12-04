using System;
using System.Linq.Expressions;
using AutoValidator.Impl;
using AutoValidator.Tests.Models;
using NUnit.Framework;
using Shouldly;

namespace AutoValidator.Tests
{
    [TestFixture]
    public class ObjectValidatorErrorMessageFactoryTests
    {
        [Test]
        public void Invoke_GivenMemberExpression_ReturnsFormatAndPropertyName()
        {
            // arrange
            var factory = new ObjectValidatorErrorMessageFactory<Model3, string>();
            factory.SetPropName("EmailAddress");
            factory.SetErrorFormat("{0} is not valid");
            Expression<Func<string, bool>> expression = email => email.Length > 5;
            factory.SetupExpression(expression);

            // act
            var result = factory.Invoke(new Model3 { EmailAddress = "a" });

            // assert
            result.Item1.ShouldBe("{0} is not valid");
            result.Item2.ShouldBe(new object[] { "EmailAddress" });
        }

        [Test]
        public void Invoke_GivenObjectMemberExpression_ReturnsFormatAndPropertyName()
        {
            // arrange
            var factory = new ObjectValidatorErrorMessageFactory<Model3, int>();
            factory.SetPropName("Number");
            factory.SetErrorFormat("{0} must exceed category length");
            Expression<Func<int, Model3, bool>> expression = (number, model) => number > model.Category.Length;
            factory.SetupExpression(expression);

            // act
            var result = factory.Invoke(new Model3 { Category = "abc", Number = 1 });

            // assert
            result.Item1.ShouldBe("{0} must exceed category length");
            result.Item2.ShouldBe(new object[] { "Number" });
        }

        [Test]
        public void Invoke_GivenNoExpression_ThrowsArgumentNullException()
        {
            // arrange
            var factory = new ObjectValidatorErrorMessageFactory<Model3, int>();
            factory.SetPropName("Number");
            factory.SetErrorFormat("{0} is wrong");

            // act
            Action action = () => factory.Invoke(new Model3());

            // assert
            action.ShouldThrow<ArgumentNullException>();
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void SetErrorFormat_GivenBlankMessage_ThrowsArgumentNullException(string message)
        {
            // arrange
            var factory = new ObjectValidatorErrorMessageFactory<Model3, int>();

            // act
            Action action = () => factory.SetErrorFormat(message);

            // assert
            action.ShouldThrow<ArgumentNullException>();
        }
    }
}
