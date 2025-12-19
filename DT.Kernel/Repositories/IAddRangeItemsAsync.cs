using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DT.Kernel
{
    /// <summary>
    /// Репозиторий добавления списка сущностей
    /// </summary>
    /// <typeparam name="TAggregate">Агрегат</typeparam>
    public interface IAddRangeItemsAsync<TAggregate> where TAggregate : IAggregateRoot
    {
        /// <summary>
        /// Добавление списка агрегатов
        /// </summary>
        /// <param name="items">Агрегаты</param>
        /// <param name="cancellationToken">Токен отмены</param>
        Task AddAsync(IEnumerable<TAggregate> items, CancellationToken cancellationToken = default);
    }
}
