using System.Linq.Expressions;

namespace SBS_Flow.Application.Common.Specifications
{
    public interface ISpecification<TEntity>
    {
        Expression<Func<TEntity, bool>>? Criteria { get; }

        List<Expression<Func<TEntity, object>>> Includes { get; }

        Expression<Func<TEntity, object>>? OrderBy { get; }

        Expression<Func<TEntity, object>>? OrderByDescending { get; }

        bool AsNoTracking => false;
    }
}
