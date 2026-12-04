using System;
using System.Linq.Expressions;
using AutoValidator.Helpers;
using AutoValidator.Interfaces;

namespace AutoValidator.Impl
{
    public abstract class ClassObjectValidatorBase<T, TMember> : IObjectValidator<T>
    {
        public string PropName { get; }
        public string FunctionDescription { get; }
        public string ErrorMessage { get; protected set; } = string.Empty;

        protected Func<T, TMember> MemberSelector { get; }
        protected IValidatorExpression ValidatorExpression { get; }

        private readonly IMemberValidationFunc<T, TMember> _memberValidation;
        private readonly IValidationExpressionErrorMessageFactory<T, TMember> _validationExpressionErrorMessageFactory;

        protected ClassObjectValidatorBase(Expression<Func<T, TMember>> memberSelectorExpression, Expression<Func<TMember, IValidatorExpression, bool>> memberValidationFunc)
        {
            PropName = ReflectionHelper.FindProperty(memberSelectorExpression).Name;
            MemberSelector = memberSelectorExpression.Compile();
            ValidatorExpression = new ClassValidatorExpression();
            FunctionDescription = DescribeFunction(memberValidationFunc);
            _memberValidation = new MemberValidationFunc<T, TMember>(memberValidationFunc.Compile());

            _validationExpressionErrorMessageFactory = new ValidationExpressionErrorMessageFactory<T, TMember>();
            _validationExpressionErrorMessageFactory.SetPropName(PropName);
            _validationExpressionErrorMessageFactory.SetupExpression(memberValidationFunc);
        }

        protected ClassObjectValidatorBase(Expression<Func<T, TMember>> memberSelectorExpression, Expression<Func<TMember, T, IValidatorExpression, bool>> memberValidationFunc)
        {
            PropName = ReflectionHelper.FindProperty(memberSelectorExpression).Name;
            MemberSelector = memberSelectorExpression.Compile();
            ValidatorExpression = new ClassValidatorExpression();
            FunctionDescription = DescribeFunction(memberValidationFunc);
            _memberValidation = new MemberAndClassValidationFunc<T, TMember>(memberValidationFunc.Compile());

            _validationExpressionErrorMessageFactory = new ValidationExpressionErrorMessageFactory<T, TMember>();
            _validationExpressionErrorMessageFactory.SetPropName(PropName);
            _validationExpressionErrorMessageFactory.SetupExpression(memberValidationFunc);
        }

        public bool Validate(T obj)
        {
            var valid = Validate(obj, out var errorMessage);
            ErrorMessage = errorMessage;
            return valid;
        }

        public bool Validate(T obj, out string errorMessage)
        {
            var member = MemberSelector.Invoke(obj);
            var valid = _memberValidation.Invoke(obj, member, ValidatorExpression);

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

        private static string DescribeFunction(LambdaExpression memberValidationFunc)
        {
            if (memberValidationFunc.Body is MethodCallExpression methodCall)
            {
                return methodCall.Method.Name;
            }

            return memberValidationFunc.Body.ToString();
        }
    }
}
