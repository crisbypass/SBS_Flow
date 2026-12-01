using Microsoft.EntityFrameworkCore;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Common.Specifications;
using SBS_Flow.Infrastructure.Persistence.Context;

namespace SBS_Flow.Infrastructure.Persistence.Repositories
{
    public class EfRepository<TEntity>(
    SBSFlowDbContext context)
    : IRepository<TEntity>
    where TEntity : class
    {
        protected readonly SBSFlowDbContext Context = context;
        protected readonly DbSet<TEntity> DbSet = context.Set<TEntity>();
        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await DbSet.AddAsync(entity, cancellationToken);
        }
        public void Update(TEntity entity)
        {
            DbSet.Update(entity);
        }
        public void Remove(TEntity entity)
        {
            DbSet.Remove(entity);
        }
        public async Task<TEntity?> GetFirstOrDefaultAsync(
            ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default)
        {
            return await ApplySpecification(specification).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<IReadOnlyList<TEntity>> GetManyAsync(
            ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default)
        {
            return await ApplySpecification(specification)
                .ToListAsync(cancellationToken);
        }
        public async Task<PagedResult<TEntity>> GetPagedAsync(
            ISpecification<TEntity> specification,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = ApplySpecification(specification);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<TEntity>(
                items,
                page,
                pageSize,
                totalCount);
        }
        private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity> specification)
        {
            IQueryable<TEntity> query = DbSet;

            if (specification.AsNoTracking)
                query = query.AsNoTracking();

            if (specification.Criteria is not null)
                query = query.Where(specification.Criteria);

            if (specification.Includes.Count > 0)
            {
                query = specification.Includes.Aggregate(
                    query,
                    (current, include) => current.Include(include));
            }

            if (specification.OrderBy is not null)
                query = query.OrderBy(specification.OrderBy);

            if (specification.OrderByDescending is not null)
                query = query.OrderByDescending(specification.OrderByDescending);

            return query;
        }
    }
}
