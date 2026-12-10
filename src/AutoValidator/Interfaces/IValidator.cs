using System;
using System.Linq.Expressions;
using AutoValidator.Models;

namespace AutoValidator.Interfaces
{
    public interface IValidator
    {        
        ValidationResult Validate();

        /// <summary>
        /// checks to see if a string is a valid email address
        /// </summary>
        /// <param name="email">the value of the email address to be checked</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        IValidator IsEmailAddress(string? email, string propName = "email", string? message = null);

        //string expressions

        /// <summary>
        /// checks if a string is not null or empty
        /// </summary>
        /// <param name="text">string to be checked</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        IValidator NotNullOrEmpty(string? text, string propName, string? message = null);

        /// <summary>
        /// Checks to see if a string is of a minimum length
        /// null strings will return false
        /// </summary>
        /// <param name="text">string to be checked</param>
        /// <param name="minLength">min length of the string</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        IValidator MinLength(string? text, int minLength, string propName, string? message = null);

        /// <summary>
        /// Checks to see if a string is a maximum length
        /// null strings will return false
        /// </summary>
        /// <param name="text">string to be checked</param>
        /// <param name="minLength">max length of the string</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        IValidator MaxLength(string? text, int maxLength, string propName, string? message = null);


        //int expressions 
        /// <summary>
        /// Is the value at least equal to the min
        /// </summary>
        /// <param name="value"></param>
        /// <param name="min"></param>
        /// <param name="propName"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        IValidator MinValue(int value, int min, string propName, string? message = null);

        IValidator MinValue(long value, long min, string propName, string? message = null);

        IValidator MinValue(decimal value, decimal min, string propName, string? message = null);

        /// <summary>
        /// Is the value no greater than the max
        /// </summary>
        IValidator MaxValue(int value, int max, string propName, string? message = null);

        IValidator MaxValue(long value, long max, string propName, string? message = null);

        IValidator MaxValue(decimal value, decimal max, string propName, string? message = null);

        /// <summary>
        /// Checks a string is not null and its length is between minLength and maxLength (inclusive)
        /// </summary>
        IValidator LengthBetween(string? text, int minLength, int maxLength, string propName, string? message = null);

        /// <summary>
        /// Checks a Guid is not Guid.Empty (or null)
        /// </summary>
        IValidator IsNotEmpty(Guid value, string propName, string? message = null);

        IValidator IsNotEmpty(Guid? value, string propName, string? message = null);

        /// <summary>
        /// Checks to see if the object is not null
        /// </summary>
        /// <param name="obj">object to check is not null</param>
        /// <param name="propName">The name of the property, to be used in errors</param>

        /// <returns></returns>
        IValidator IsNotNull(object? obj, string propName, string? message = null);

        IValidator IsNullOrNotEmpty(Guid? value, string propName, string? message = null);

        IValidator TrimmedLengthBetween(string? text, int minLength, int maxLength, string propName, string? message = null);

        IValidator IsNullOrMaxLength(string? text, int maxLength, string propName, string? message = null);

        IValidator ValueBetween(int value, int min, int max, string propName, string? message = null);

        IValidator IsNullOrValueBetween(int? value, int min, int max, string propName, string? message = null);

        IValidator IsNullOrMinValue(int? value, int min, string propName, string? message = null);

        IValidator IsNullOrMinValue(long? value, long min, string propName, string? message = null);

        IValidator IsDefined<TEnum>(TEnum value, string propName, string? message = null) where TEnum : struct, Enum;

        IValidator IsNullOrDefined<TEnum>(TEnum? value, string propName, string? message = null) where TEnum : struct, Enum;

        /// <summary>
        /// Custom validation expression
        /// </summary>
        /// <typeparam name="TMember">The type to be validated</typeparam>
        /// <param name="value">Value to be validated</param>
        /// <param name="memberValidationFunc">Function to validate the value</param>
        /// <param name="propName">Name of the property to be used in errors</param>
        /// <param name="errorMessage">Error message string format {0} will be the property name</param>
        /// <returns></returns>
        IValidator Custom<TMember>(TMember value, Func<TMember, bool> memberValidationFunc, string propName, string errorMessage);

        /// <summary>
        /// Custom validation expression that can take a class and use property expressions
        /// </summary>
        /// <typeparam name="T">Type of object to be used for validation</typeparam>
        /// <typeparam name="TMember">Type of property to be validated</typeparam>
        /// <param name="value">validation object of type T to be used in property expression</param>
        /// <param name="memberSelectorExpression">expression to get TMember property from object T</param>
        /// <param name="memberValidationFunc">expression to validate the property</param>
        /// <param name="errorMessage">Error message string format</param>
        /// <returns></returns>
        IValidator Custom<T, TMember>(T value, Expression<Func<T, TMember>> memberSelectorExpression, Func<TMember, bool> memberValidationFunc, string errorMessage) where T : class;
    }

    public interface IValidatorExpression
    {
        /// <summary>
        /// Will ignore this property in when an object is validated.
        /// </summary>
        /// <returns>bool</returns>
        bool Ignore();

        /// <summary>
        /// checks to see if a string is a valid email address
        /// </summary>
        /// <param name="email">the value of the email address to be checked</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        bool IsEmailAddress(string? email, string? message = null);

        //string expressions

        /// <summary>
        /// checks if a string is not null or empty
        /// </summary>
        /// <param name="text">string to be checked</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        bool NotNullOrEmpty(string? text, string? message = null);

        /// <summary>
        /// Checks to see if a string is of a minimum length
        /// null strings will return false
        /// </summary>
        /// <param name="text">string to be checked</param>
        /// <param name="minLength">min length of the string</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        bool MinLength(string? text, int minLength, string? message = null);

        /// <summary>
        /// Checks to see if a string is a maximum length
        /// null strings will return false
        /// </summary>
        /// <param name="text">string to be checked</param>
        /// <param name="minLength">max length of the string</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        bool MaxLength(string? text, int maxLength, string? message = null);

        //int expressions
        /// <summary>
        /// Is the value at least equal to the min
        /// </summary>
        /// <param name="value">Value to be checked</param>
        /// <param name="min">Minimum the value should be</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        bool MinValue(int value, int min, string? message = null);

        bool MinValue(long value, long min, string? message = null);

        bool MinValue(decimal value, decimal min, string? message = null);

        /// <summary>
        /// Is the value no greater than the max
        /// </summary>
        /// <param name="value">Value to be checked</param>
        /// <param name="max">Maximum the value can be</param>
        /// <param name="message">optional error message, leave blank to use default</param>
        /// <returns>bool</returns>
        bool MaxValue(int value, int max, string? message = null);

        bool MaxValue(long value, long max, string? message = null);

        bool MaxValue(decimal value, decimal max, string? message = null);

        /// <summary>
        /// Checks a string is not null and its length is between minLength and maxLength (inclusive)
        /// </summary>
        bool LengthBetween(string? text, int minLength, int maxLength, string? message = null);

        /// <summary>
        /// Checks a Guid is not Guid.Empty (or null)
        /// </summary>
        bool IsNotEmpty(Guid value, string? message = null);

        bool IsNotEmpty(Guid? value, string? message = null);

        /// <summary>
        /// Check if an object is null or not.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        bool IsNotNull(object? obj, string? message = null);

        /// <summary>
        /// Checks a Guid is either null or not Guid.Empty, for optional ids
        /// </summary>
        bool IsNullOrNotEmpty(Guid? value, string? message = null);

        /// <summary>
        /// Checks a string's length, ignoring leading and trailing white space, is between minLength and maxLength (inclusive).
        /// Null strings count as empty.
        /// </summary>
        bool TrimmedLengthBetween(string? text, int minLength, int maxLength, string? message = null);

        /// <summary>
        /// Checks a string is either null or no longer than maxLength, for optional text
        /// </summary>
        bool IsNullOrMaxLength(string? text, int maxLength, string? message = null);

        /// <summary>
        /// Checks the value is between min and max (inclusive)
        /// </summary>
        bool ValueBetween(int value, int min, int max, string? message = null);

        /// <summary>
        /// Checks the value is either null or between min and max (inclusive)
        /// </summary>
        bool IsNullOrValueBetween(int? value, int min, int max, string? message = null);

        /// <summary>
        /// Checks the value is either null or at least min
        /// </summary>
        bool IsNullOrMinValue(int? value, int min, string? message = null);

        bool IsNullOrMinValue(long? value, long min, string? message = null);

        /// <summary>
        /// Checks the value is one of the enum's defined values
        /// </summary>
        bool IsDefined<TEnum>(TEnum value, string? message = null) where TEnum : struct, Enum;

        /// <summary>
        /// Checks the value is either null or one of the enum's defined values
        /// </summary>
        bool IsNullOrDefined<TEnum>(TEnum? value, string? message = null) where TEnum : struct, Enum;
    }

}