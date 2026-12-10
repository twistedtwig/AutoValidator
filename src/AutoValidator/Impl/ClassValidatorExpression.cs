using System;
using System.Text.RegularExpressions;
using AutoValidator.Interfaces;

namespace AutoValidator.Impl
{
    public class ClassValidatorExpression : IValidatorExpression
    {
        public bool Ignore()
        {
            // doesn't need to do anything.  it is just here to ensure we can tell system to ignore a property.
            return true;
        }

        public bool IsEmailAddress(string? email, string? message = null)
        {
            bool valid = false;
            if (!string.IsNullOrWhiteSpace(email))
            {
                string exp = @"^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-||_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+([a-z]+|\d|-|\.{0,1}|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])?([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))$";

                valid = new Regex(exp, RegexOptions.IgnoreCase).IsMatch(email);
            }

            return valid;
        }

        public bool NotNullOrEmpty(string? text, string? message = null)
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        public bool MinLength(string? text, int minLength, string? message = null)
        {
            return text != null && text.Length >= minLength;
        }

        public bool MaxLength(string? text, int maxLength, string? message = null)
        {
            return text != null && text.Length <= maxLength;
        }

        public bool MinValue(int value, int min, string? message = null)
        {
            return value >= min;
        }

        public bool MinValue(long value, long min, string? message = null)
        {
            return value >= min;
        }

        public bool MinValue(decimal value, decimal min, string? message = null)
        {
            return value >= min;
        }

        public bool MaxValue(int value, int max, string? message = null)
        {
            return value <= max;
        }

        public bool MaxValue(long value, long max, string? message = null)
        {
            return value <= max;
        }

        public bool MaxValue(decimal value, decimal max, string? message = null)
        {
            return value <= max;
        }

        public bool LengthBetween(string? text, int minLength, int maxLength, string? message = null)
        {
            return text != null && text.Length >= minLength && text.Length <= maxLength;
        }

        public bool IsNotEmpty(Guid value, string? message = null)
        {
            return value != Guid.Empty;
        }

        public bool IsNotEmpty(Guid? value, string? message = null)
        {
            return value.HasValue && value.Value != Guid.Empty;
        }

        public bool IsNotNull(object? obj, string? message = null)
        {
            return obj != null;
        }

        public bool IsNullOrNotEmpty(Guid? value, string? message = null)
        {
            return !value.HasValue || value.Value != Guid.Empty;
        }

        public bool TrimmedLengthBetween(string? text, int minLength, int maxLength, string? message = null)
        {
            var length = text?.Trim().Length ?? 0;
            return length >= minLength && length <= maxLength;
        }

        public bool IsNullOrMaxLength(string? text, int maxLength, string? message = null)
        {
            return text == null || text.Length <= maxLength;
        }

        public bool ValueBetween(int value, int min, int max, string? message = null)
        {
            return value >= min && value <= max;
        }

        public bool IsNullOrValueBetween(int? value, int min, int max, string? message = null)
        {
            return !value.HasValue || ValueBetween(value.Value, min, max);
        }

        public bool IsNullOrMinValue(int? value, int min, string? message = null)
        {
            return !value.HasValue || value.Value >= min;
        }

        public bool IsNullOrMinValue(long? value, long min, string? message = null)
        {
            return !value.HasValue || value.Value >= min;
        }

        public bool IsDefined<TEnum>(TEnum value, string? message = null) where TEnum : struct, Enum
        {
            return Enum.IsDefined(typeof(TEnum), value);
        }

        public bool IsNullOrDefined<TEnum>(TEnum? value, string? message = null) where TEnum : struct, Enum
        {
            return !value.HasValue || IsDefined(value.Value);
        }
    }
}
