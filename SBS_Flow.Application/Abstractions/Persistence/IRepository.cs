using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Common.Specifications;

namespace SBS_Flow.Application.Abstractions.Persistence
{
    public interface IRepository<TEntity>
    where TEntity : class
    {
        Task<TEntity?> GetFirstOrDefaultAsync(
            ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> GetManyAsync(
            ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default);
        Task<PagedResult<TEntity>> GetPagedAsync(
            ISpecification<TEntity> specification,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
        void Update(TEntity entity);
        void Remove(TEntity entity);
    }
}
