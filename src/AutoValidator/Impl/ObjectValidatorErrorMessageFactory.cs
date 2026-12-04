using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using AutoValidator.Interfaces;

namespace AutoValidator.Impl
{
    public class ObjectValidatorErrorMessageFactory<T, TMember> : ValidatorErrorMessageFactoryBase<T, TMember>, IObjectValidatorErrorMessageFactory<T, TMember>
    {
        private string? _messageFormatString;
        private Expression<Func<TMember, bool>>? _memberExpression;
        private Expression<Func<TMember, T, bool>>? _objectMemberExpression;

        public void SetErrorFormat(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentNullException(nameof(message), "error message format string must be provided");
            }

            _messageFormatString = message;
        }

        public void SetupExpression(Expression<Func<TMember, bool>> exp)
        {
            if (_objectMemberExpression != null)
            {
                throw new ArgumentException("object member expression is already set, cannot set both expressions");
            }

            _memberExpression = exp ?? throw new ArgumentNullException(nameof(exp), "member expression must be provided");
        }

        public void SetupExpression(Expression<Func<TMember, T, bool>> exp)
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

            if (string.IsNullOrWhiteSpace(_messageFormatString))
            {
                throw new ArgumentNullException("ErrorFormat", "error message format must be set before invoke is executed");
            }

            if (_memberExpression == null && _objectMemberExpression == null)
            {
                throw new ArgumentNullException("exp", "one of the member expressions must be set before invoke is executed");
            }

            return new Tuple<string, List<object?>>(_messageFormatString!, new List<object?> { PropName });
        }
    }
}
