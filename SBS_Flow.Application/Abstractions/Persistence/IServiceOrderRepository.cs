
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.Abstractions.Persistence
{
    public interface IServiceOrderRepository
    : IRepository<ServiceOrder>
    {
        Task<ServiceOrder?> GetByIdWithCustomerAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ServiceOrder>> GetAllWithCustomerAsync(CancellationToken cancellationToken = default);
    }
}
