using SBS_Flow.Application.Common.Specifications;
using SBS_Flow.Domain.Entities;
using System.Linq.Expressions;

namespace SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenseById
{
    public sealed class GetServiceExpenseByIdSpecification(Guid id)
    : ISpecification<ServiceExpense>
    {
        public Expression<Func<ServiceExpense, bool>>? Criteria => x => x.Id == id;
        public List<Expression<Func<ServiceExpense, object>>> Includes => [];
        public Expression<Func<ServiceExpense, object>>? OrderBy => null;
        public Expression<Func<ServiceExpense, object>>? OrderByDescending => null;
        public bool AsNoTracking => true;
    }
}
