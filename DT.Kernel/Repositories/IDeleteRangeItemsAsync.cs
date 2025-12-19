using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DT.Kernel
{
    /// <summary>
    /// Репозиторий удаления списка агрегатов
    /// </summary>
    /// <typeparam name="TAggregate">Агрегат</typeparam>
    public interface IDeleteRangeItemsAsync<TAggregate> where TAggregate : IAggregateRoot
    {
        /// <summary>
        /// Удаление списка агрегатов
        /// </summary>
        /// <param name="items">Список агрегатов</param>
        /// <param name="cancellationToken">Токен отмены</param>
        Task Delete(IEnumerable<TAggregate> items, CancellationToken cancellationToken = default);
    }
}
