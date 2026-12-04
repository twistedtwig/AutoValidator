using System;
using System.Collections.Generic;
using System.Linq;
using AutoValidator.Helpers;

namespace AutoValidator.Models
{
    public class ValidationResult
    {
        private readonly bool _useCamelCase;
        private Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();

        public ValidationResult()
        {
            Success = true;
        }

        public ValidationResult(ValidatorSettings settings, bool success = true)
        {
            _useCamelCase = settings.UseCamelCase;
            Success = success;
        }

        public bool Success { get; set; }

        public Dictionary<string, List<string>> Errors
        {
            get => _errors;
            set => _errors = value ?? new Dictionary<string, List<string>>();
        }

        public static ValidationResult SuccessResult => new ValidationResult { Success = true };

        public static ValidationResult Failure(string property, string message)
        {
            var result = new ValidationResult();
            result.AddError(property, message);
            return result;
        }

        public void AddError(string propName, string errorMessage)
        {
            var name = _useCamelCase ? propName.ToCamelCase() : propName;
            Errors.AddItemToList(name, errorMessage);
            Success = false;
        }

        public ValidationResult Merge(ValidationResult other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            foreach (var error in other.Errors.ToList())
            {
                foreach (var message in error.Value.ToList())
                {
                    Errors.AddItemToList(error.Key, message);
                }
            }

            Success = Success && other.Success;
            return this;
        }
    }
}
