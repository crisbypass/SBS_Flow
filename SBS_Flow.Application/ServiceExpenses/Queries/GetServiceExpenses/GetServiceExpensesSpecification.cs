using SBS_Flow.Application.Common.Specifications;
using SBS_Flow.Domain.Entities;
using System.Linq.Expressions;

namespace SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenses
{
    public sealed class GetServiceExpensesSpecification(Guid? serviceOrderId = null)
    : ISpecification<ServiceExpense>
    {
        public Expression<Func<ServiceExpense, bool>>? Criteria =>
            serviceOrderId.HasValue ?
            x => x.ServiceOrderId == serviceOrderId.Value
            : null;
        public List<Expression<Func<ServiceExpense, object>>> Includes => [];
        public Expression<Func<ServiceExpense, object>>? OrderBy => x => x.IncurredAt;
        public Expression<Func<ServiceExpense, object>>? OrderByDescending => null;
        public bool AsNoTracking => true;
    }
}
