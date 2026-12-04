using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace AutoValidator.Helpers
{
    internal class ValueExtractor<T, TMember> : ExpressionVisitor
    {
        private readonly Dictionary<Type, Dictionary<string, object?>> _anonymousFields;
        private readonly T _item;

        public ValueExtractor(T item)
        {
            Arguments = new List<object?>();
            _anonymousFields = new Dictionary<Type, Dictionary<string, object?>>();

            _item = item;
        }

        public List<object?> Arguments { get; }

        protected override Expression VisitMember(MemberExpression node)
        {
            var memberName = node.Member.Name;
            var type = node.Member.DeclaringType;

            if (node.NodeType == ExpressionType.MemberAccess
                && node.Expression is MemberExpression memberExpression
                && memberExpression.Expression is ParameterExpression)
            {
                var parentValue = GetPropertyValueOfItem(memberExpression.Member.Name);
                if (parentValue != null)
                {
                    Arguments.Add(parentValue.GetType().GetProperty(memberName)?.GetValue(parentValue));
                }
            }

            var baseResult = base.VisitMember(node);

            if (type != null && _anonymousFields.TryGetValue(type, out var fields))
            {
                Arguments.Add(fields[memberName]);
            }

            return baseResult;
        }

        protected override Expression VisitMethodCall(MethodCallExpression expression)
        {
            if (expression.Object is MemberExpression propertyToCallMethodOn)
            {
                if (propertyToCallMethodOn.Expression is ParameterExpression)
                {
                    ProcessParameterExpressionToGetArgument(propertyToCallMethodOn, expression.Method, expression.Arguments);
                }

                if (propertyToCallMethodOn.Expression?.NodeType == ExpressionType.MemberAccess)
                {
                    ProcessMemberAccessToGetArgument(propertyToCallMethodOn);
                }
            }

            return base.VisitMethodCall(expression);
        }

        protected override Expression VisitConstant(ConstantExpression node)
        {
            var constantType = node.Type;
            if (IsSimpleValueType(constantType))
            {
                Arguments.Add(node.Value);
            }
            else if (IsAnonymousType(constantType) && !_anonymousFields.ContainsKey(constantType))
            {
                var fields = new Dictionary<string, object?>();
                _anonymousFields.Add(constantType, fields);

                foreach (var field in constantType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.GetField))
                {
                    fields.Add(field.Name, field.GetValue(node.Value));
                }
            }

            return base.VisitConstant(node);
        }

        private object? GetPropertyValueOfItem(string propertyName)
        {
            var property = typeof(T).GetProperty(propertyName);
            return property?.GetValue(_item);
        }

        private void ProcessMemberAccessToGetArgument(MemberExpression propertyToCallMethodOn)
        {
            if (propertyToCallMethodOn.Expression is MemberExpression propertyAccessExpression
                && propertyAccessExpression.Expression is ParameterExpression)
            {
                var value = GetPropertyValueOfItem(propertyAccessExpression.Member.Name);
                var result = value?.GetType().GetProperty(propertyToCallMethodOn.Member.Name)?.GetValue(value, null);
                if (result != null)
                {
                    Arguments.Add(result);
                }
            }
        }

        private void ProcessParameterExpressionToGetArgument(MemberExpression propertyToCallMethodOn, MethodInfo method, ReadOnlyCollection<Expression> arguments)
        {
            var value = GetPropertyValueOfItem(propertyToCallMethodOn.Member.Name);
            if (value == null)
            {
                return;
            }

            var methodArguments = arguments.OfType<ConstantExpression>().Select(argument => argument.Value).ToArray();
            if (methodArguments.Length != arguments.Count)
            {
                return;
            }

            var result = method.Invoke(value, methodArguments);
            if (result != null)
            {
                Arguments.Add(result);
            }
        }

        private static bool IsSimpleValueType(Type type)
        {
            var underlyingType = Nullable.GetUnderlyingType(type) ?? type;
            return underlyingType.IsPrimitive
                || underlyingType == typeof(string)
                || underlyingType == typeof(decimal)
                || underlyingType == typeof(Guid)
                || underlyingType == typeof(DateTime);
        }

        private static bool IsAnonymousType(Type type)
        {
            var hasSpecialChars = type.Name.Contains("<") || type.Name.Contains(">");
            return hasSpecialChars && type.GetCustomAttributes(typeof(CompilerGeneratedAttribute), inherit: false).Any();
        }
    }
}
