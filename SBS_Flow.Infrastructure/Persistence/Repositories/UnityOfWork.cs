using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Infrastructure.Persistence.Context;

namespace SBS_Flow.Infrastructure.Persistence.Repositories
{
    public sealed class EfUnitOfWork(
    SBSFlowDbContext context)
    : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return context.SaveChangesAsync(cancellationToken);
        }
    }
}
