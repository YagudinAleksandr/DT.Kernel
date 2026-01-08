using System;
using System.Linq.Expressions;

namespace DT.Kernel
{
    /// <summary>
    /// Базовый интерфейс спецификации для сущности T.
    /// Определяет правило отбора объектов.
    /// </summary>
    public interface ISpecification<T>
    {
        /// <summary>
        /// Возвращает выражение-предикат для фильтрации.
        /// Используется в LINQ to Entities.
        /// </summary>
        Expression<Func<T, bool>> ToExpression();
    }
}
