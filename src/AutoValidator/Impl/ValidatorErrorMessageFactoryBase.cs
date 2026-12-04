using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using AutoValidator.Helpers;

namespace AutoValidator.Impl
{
    public abstract class ValidatorErrorMessageFactoryBase<T, TMember>
    {
        protected string? PropName;

        public void SetPropName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(name), "Propname must be provided");
            }

            PropName = name;
        }

        protected string GetArgumentMessageOverride(T obj, MethodCallExpression methodCall, int index)
        {
            var values = GetArgumentValue(obj, methodCall.Arguments[index]);
            return values.Count > 0 && values[0] != null ? values[0]!.ToString() ?? string.Empty : string.Empty;
        }

        protected List<object?> GetArgumentValue(T obj, Expression argumentExpression)
        {
            var visitor = new ValueExtractor<T, TMember>(obj);
            visitor.Visit(argumentExpression);

            return visitor.Arguments;
        }
    }
}
