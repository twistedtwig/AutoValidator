using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using AutoValidator.Constants;
using AutoValidator.Interfaces;

namespace AutoValidator.Impl
{
    public class ValidationExpressionErrorMessageFactory<T, TMember> : ValidatorErrorMessageFactoryBase<T, TMember>, IValidationExpressionErrorMessageFactory<T, TMember>
    {
        private Expression<Func<TMember, IValidatorExpression, bool>>? _memberExpression;
        private Expression<Func<TMember, T, IValidatorExpression, bool>>? _objectMemberExpression;

        public void SetupExpression(Expression<Func<TMember, IValidatorExpression, bool>> exp)
        {
            if (_objectMemberExpression != null)
            {
                throw new ArgumentException("object member expression is already set, cannot set both expressions");
            }

            _memberExpression = exp ?? throw new ArgumentNullException(nameof(exp), "member expression must be provided");
        }

        public void SetupExpression(Expression<Func<TMember, T, IValidatorExpression, bool>> exp)
        {
            if (_memberExpression != null)
            {
                throw new ArgumentException("member expression is already set, cannot set both expressions");
            }

            _objectMemberExpression = exp ?? throw new ArgumentNullException(nameof(exp), "object member expression must be provided");
        }

        public Tuple<string, List<object?>> Invoke(T obj)
        {
            if (string.IsNullOrWhiteSpace(PropName))
            {
                throw new ArgumentNullException("Propname", "Propname must be set before invoke is executed");
            }

            var body = _memberExpression?.Body ?? _objectMemberExpression?.Body;
            if (body == null)
            {
                throw new ArgumentNullException("exp", "one of the member expressions must be set before invoke is executed");
            }

            if (!(body is MethodCallExpression methodCall))
            {
                throw new ArgumentOutOfRangeException("exp", "No valid expression found");
            }

            return ExamineMethod(obj, methodCall, PropName!);
        }

        private Tuple<string, List<object?>> ExamineMethod(T obj, MethodCallExpression methodCall, string propName)
        {
            var methodName = methodCall.Method.Name;
            if (methodCall.Method.DeclaringType != typeof(IValidatorExpression)
                || !ValidationMessageConstStrings.DefaultMessages.TryGetValue(methodName, out var defaultFormat))
            {
                throw new ArgumentOutOfRangeException(nameof(methodCall), "unknown IValidatorExpression expression method");
            }

            var variables = new List<object?>();
            var format = defaultFormat;
            var argumentCount = methodCall.Arguments.Count;

            if (argumentCount > 1)
            {
                var messageOverride = GetArgumentMessageOverride(obj, methodCall, argumentCount - 1);
                if (!string.IsNullOrWhiteSpace(messageOverride))
                {
                    format = messageOverride;
                }

                for (var argumentIndex = 1; argumentIndex < argumentCount - 1; argumentIndex++)
                {
                    variables.AddRange(GetArgumentValue(obj, methodCall.Arguments[argumentIndex]));
                }
            }

            variables.Add(propName);

            return new Tuple<string, List<object?>>(format, variables);
        }
    }
}
