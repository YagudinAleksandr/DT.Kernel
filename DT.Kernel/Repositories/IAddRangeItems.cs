using System.Collections.Generic;

namespace DT.Kernel
{
    /// <summary>
    /// Репозиторий добавления списка сущностей
    /// </summary>
    /// <typeparam name="TAggregate">Агрегат</typeparam>
    public interface IAddRangeItems<TAggregate> where TAggregate : IAggregateRoot
    {
        /// <summary>
        /// Добавление списка агрегатов
        /// </summary>
        /// <param name="items">Агрегаты</param>
        void Add(IEnumerable<TAggregate> items);
    }
}
