using SBS_Flow.Application.Common.Results;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.Abstractions.Persistence
{
    public interface IServiceExpenseRepository
    : IRepository<ServiceExpense>
    {
        Task<ServiceExpense?> GetByIdWithServiceOrderAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<PagedResult<ServiceExpense>> GetPagedWithServiceOrderAsync(
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
