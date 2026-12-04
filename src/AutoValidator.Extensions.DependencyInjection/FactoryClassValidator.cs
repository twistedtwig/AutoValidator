using AutoValidator.Interfaces;
using AutoValidator.Models;

namespace AutoValidator.Extensions.DependencyInjection
{
    internal sealed class FactoryClassValidator<T> : IClassValidator<T> where T : class
    {
        private readonly IClassValidator<T> _validator;

        public FactoryClassValidator(IValidatorFactory validatorFactory)
        {
            _validator = validatorFactory.Create<T>();
        }

        public ValidationResult Validate(T item)
        {
            return _validator.Validate(item);
        }
    }
}
