using System;
using System.Linq.Expressions;
using AutoValidator.Interfaces;
using AutoValidator.Models;

namespace AutoValidator.Impl
{
    public class MappingExpression<T> : MappingExpressionBase<T>, IMappingExpression<T>
    {
        private const string DefaultCustomErrorMessage = "{0} did not pass validation";

        public ValidationResult Validate(T obj, ValidatorSettings settings)
        {
            var result = new ValidationResult(settings);

            foreach (var constraint in Constraints)
            {
                if (!constraint.Validate(obj, out var errorMessage))
                {
                    result.Success = false;
                    result.AddError(constraint.PropName, errorMessage);
                }
            }

            return result;
        }

        public IMappingExpression<T> ForMember<TMember>(Expression<Func<T, TMember>> memberSelectorExpression, Expression<Func<TMember, IValidatorExpression, bool>> memberValidationExpression)
        {
            Constraints.Add(new ClassObjectValidator<T, TMember>(memberSelectorExpression, memberValidationExpression));
            return this;
        }

        public IMappingExpression<T> ForMember<TMember>(Expression<Func<T, TMember>> memberSelectorExpression, Expression<Func<TMember, T, IValidatorExpression, bool>> memberValidationExpression)
        {
            Constraints.Add(new ClassObjectValidator<T, TMember>(memberSelectorExpression, memberValidationExpression));
            return this;
        }

        public IMappingExpression<T> ForMember<TMember>(Expression<Func<T, TMember>> memberSelectorExpression, Expression<Func<TMember, bool>> memberValidationFunc, string? errorMessage = null)
        {
            Constraints.Add(new ObjectValidator<T, TMember>(memberSelectorExpression, memberValidationFunc, errorMessage ?? DefaultCustomErrorMessage));
            return this;
        }

        public IMappingExpression<T> ForMember<TMember>(Expression<Func<T, TMember>> memberSelectorExpression, Expression<Func<TMember, T, bool>> memberValidationFunc, string? errorMessage = null)
        {
            Constraints.Add(new ObjectValidator<T, TMember>(memberSelectorExpression, memberValidationFunc, errorMessage ?? DefaultCustomErrorMessage));
            return this;
        }
    }
}
