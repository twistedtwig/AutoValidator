using System;
using System.Linq.Expressions;
using AutoValidator.Helpers;
using AutoValidator.Interfaces;

namespace AutoValidator.Impl
{
    public class ObjectValidator<T, TMember> : IObjectValidator<T>
    {
        private readonly Func<T, TMember> _memberSelector;
        private readonly Func<TMember, bool>? _memberValidation;
        private readonly Func<TMember, T, bool>? _memberValidationWithT;
        private readonly IObjectValidatorErrorMessageFactory<T, TMember> _validationExpressionErrorMessageFactory = new ObjectValidatorErrorMessageFactory<T, TMember>();

        public string ErrorMessage { get; private set; }
        public string PropName { get; }
        public string FunctionDescription { get; }

        public ObjectValidator(Expression<Func<T, TMember>> memberSelectorExpression, Expression<Func<TMember, bool>> memberValidation, string errorMessage)
        {
            FunctionDescription = memberValidation.ToString();
            PropName = ReflectionHelper.FindProperty(memberSelectorExpression).Name;
            _memberSelector = memberSelectorExpression.Compile();
            _memberValidation = memberValidation.Compile();
            ErrorMessage = errorMessage;

            _validationExpressionErrorMessageFactory.SetPropName(PropName);
            _validationExpressionErrorMessageFactory.SetErrorFormat(errorMessage);
            _validationExpressionErrorMessageFactory.SetupExpression(memberValidation);
        }

        public ObjectValidator(Expression<Func<T, TMember>> memberSelectorExpression, Expression<Func<TMember, T, bool>> memberValidation, string errorMessage)
        {
            FunctionDescription = memberValidation.ToString();
            PropName = ReflectionHelper.FindProperty(memberSelectorExpression).Name;
            _memberSelector = memberSelectorExpression.Compile();
            _memberValidationWithT = memberValidation.Compile();
            ErrorMessage = errorMessage;

            _validationExpressionErrorMessageFactory.SetPropName(PropName);
            _validationExpressionErrorMessageFactory.SetErrorFormat(errorMessage);
            _validationExpressionErrorMessageFactory.SetupExpression(memberValidation);
        }

        public bool Validate(T obj)
        {
            var valid = Validate(obj, out var errorMessage);
            ErrorMessage = errorMessage;
            return valid;
        }

        public bool Validate(T obj, out string errorMessage)
        {
            var member = _memberSelector.Invoke(obj);
            var valid = _memberValidation != null
                ? _memberValidation.Invoke(member)
                : _memberValidationWithT!.Invoke(member, obj);

            if (valid)
            {
                errorMessage = string.Empty;
                return true;
            }

            var formattingInfo = _validationExpressionErrorMessageFactory.Invoke(obj);
            var formatArguments = formattingInfo.Item2;
            formatArguments.Add(member);

            errorMessage = string.Format(formattingInfo.Item1, formatArguments.ToArray());
            return false;
        }
    }
}
