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
            var argument = methodCall.Arguments[index];
            if (argument is not ConstantExpression && !ParameterFinder.Uses(argument))
            {
                // A message built from other values, such as an interpolated string, has to be evaluated as a whole.
                var message = Expression.Lambda<Func<object?>>(Expression.Convert(argument, typeof(object))).Compile().Invoke();
                return message?.ToString() ?? string.Empty;
            }

            var values = GetArgumentValue(obj, argument);
            return values.Count > 0 && values[0] != null ? values[0]!.ToString() ?? string.Empty : string.Empty;
        }

        private sealed class ParameterFinder : ExpressionVisitor
        {
            private bool _found;

            public static bool Uses(Expression expression)
            {
                var finder = new ParameterFinder();
                finder.Visit(expression);
                return finder._found;
            }

            protected override Expression VisitParameter(ParameterExpression node)
            {
                _found = true;
                return node;
            }
        }

        protected List<object?> GetArgumentValue(T obj, Expression argumentExpression)
        {
            var visitor = new ValueExtractor<T, TMember>(obj);
            visitor.Visit(argumentExpression);

            return visitor.Arguments;
        }
    }
}
