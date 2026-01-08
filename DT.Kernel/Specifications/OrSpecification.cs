using System;
using System.Linq.Expressions;

namespace DT.Kernel
{
    /// <summary>
    /// Комбинатор "ИЛИ": сравнивает две спецификации.
    /// </summary>
    public class OrSpecification<T> : ISpecification<T>
    {
        /// <summary>
        /// Левая часть выражения
        /// </summary>
        private readonly ISpecification<T> _left;

        /// <summary>
        /// Правая часть выражения
        /// </summary>
        private readonly ISpecification<T> _right;

        public OrSpecification(ISpecification<T> left, ISpecification<T> right)
        {
            _left = left;
            _right = right;
        }

        /// <inheritdoc/>
        public Expression<Func<T, bool>> ToExpression()
        {
            var leftExpr = _left.ToExpression();
            var rightExpr = _right.ToExpression();

            var parameter = Expression.Parameter(typeof(T));
            var body = Expression.OrElse(
                Expression.Invoke(leftExpr, parameter),
                Expression.Invoke(rightExpr, parameter));

            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }
    }
}
