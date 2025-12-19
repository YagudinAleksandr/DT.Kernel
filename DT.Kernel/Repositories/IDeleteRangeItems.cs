using System.Collections.Generic;

namespace DT.Kernel
{
    /// <summary>
    /// Репозиторий удаления списка агрегатов
    /// </summary>
    /// <typeparam name="TAggregate">Агрегат</typeparam>
    public interface IDeleteRangeItems<TAggregate> where TAggregate : IAggregateRoot
    {
        /// <summary>
        /// Удаление списка агрегатов
        /// </summary>
        /// <param name="items">Список агрегатов</param>
        void Delete(IEnumerable<TAggregate> items);
    }
}
