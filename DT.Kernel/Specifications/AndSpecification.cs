using System;
using System.Linq.Expressions;

namespace DT.Kernel
{
    /// <summary>
    /// Комбинатор "И": объединяет две спецификации.
    /// </summary>
    public class AndSpecification<T> : ISpecification<T>
    {
        /// <summary>
        /// Левая часть выражения
        /// </summary>
        private readonly ISpecification<T> _left;

        /// <summary>
        /// Правая часть выражения
        /// </summary>
        private readonly ISpecification<T> _right;

        public AndSpecification(ISpecification<T> left, ISpecification<T> right)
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
            var body = Expression.AndAlso(
                Expression.Invoke(leftExpr, parameter),
                Expression.Invoke(rightExpr, parameter));

            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }
    }
}
