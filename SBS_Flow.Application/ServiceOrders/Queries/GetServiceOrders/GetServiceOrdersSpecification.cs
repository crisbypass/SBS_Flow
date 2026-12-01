using SBS_Flow.Application.Common.Specifications;
using SBS_Flow.Domain.Entities;
using System.Linq.Expressions;

namespace SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrders
{
    public sealed class GetServiceOrdersSpecification(Guid? customerId = null)
    : ISpecification<ServiceOrder>
    {
        public Expression<Func<ServiceOrder, object>>? OrderBy => null;
        public Expression<Func<ServiceOrder, object>>? OrderByDescending => x => x.CreatedAt;
        public List<Expression<Func<ServiceOrder, object>>> Includes => [x => x.Customer];
        public Expression<Func<ServiceOrder, bool>>? Criteria =>
            customerId.HasValue ?
            x => x.CustomerId == customerId.Value
            : null;
    }
}
