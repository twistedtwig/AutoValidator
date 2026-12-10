using System.Collections.Generic;

namespace AutoValidator.Constants
{
    public class ValidationMessageConstStrings
    {
        public static string InvalidEmail => "Invalid Email";
        public static string StringNotNullOrEmpty => "{0} can't be null or empty";
        public static string StringMinLength => "{1} must be at least {0}";
        public static string StringMaxLength => "{1} should not be longer than {0}";

        public static string IntMinValue => "{1} should be at least {0}";
        public static string Ignore => "Ignoring property {0}";
        public static string IsNotNull => "{0} Is Null";
        public static string MaxValue => "{1} should not be greater than {0}";
        public static string StringLengthBetween => "{2} must be between {0} and {1} characters long";
        public static string GuidNotEmpty => "{0} must not be empty";
        public static string GuidNullOrNotEmpty => "{0} must be left out or not be empty";
        public static string StringTrimmedLengthBetween => "{2} must be between {0} and {1} characters long, not counting leading and trailing spaces";
        public static string ValueBetween => "{2} must be between {0} and {1}";
        public static string NullOrValueBetween => "{2} must be left out or be between {0} and {1}";
        public static string NullOrMinValue => "{1} must be left out or be at least {0}";
        public static string EnumDefined => "{0} is not a valid value";

        internal static IReadOnlyDictionary<string, string> DefaultMessages { get; } = new Dictionary<string, string>
        {
            ["Ignore"] = Ignore,
            ["IsEmailAddress"] = InvalidEmail,
            ["NotNullOrEmpty"] = StringNotNullOrEmpty,
            ["MinLength"] = StringMinLength,
            ["MaxLength"] = StringMaxLength,
            ["MinValue"] = IntMinValue,
            ["IsNotNull"] = IsNotNull,
            ["MaxValue"] = MaxValue,
            ["LengthBetween"] = StringLengthBetween,
            ["IsNotEmpty"] = GuidNotEmpty,
            ["IsNullOrNotEmpty"] = GuidNullOrNotEmpty,
            ["TrimmedLengthBetween"] = StringTrimmedLengthBetween,
            ["IsNullOrMaxLength"] = StringMaxLength,
            ["ValueBetween"] = ValueBetween,
            ["IsNullOrValueBetween"] = NullOrValueBetween,
            ["IsNullOrMinValue"] = NullOrMinValue,
            ["IsDefined"] = EnumDefined,
            ["IsNullOrDefined"] = EnumDefined,
        };
    }
}
