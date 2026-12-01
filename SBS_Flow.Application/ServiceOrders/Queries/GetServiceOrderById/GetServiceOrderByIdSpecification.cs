using SBS_Flow.Application.Common.Specifications;
using SBS_Flow.Domain.Entities;
using System.Linq.Expressions;

namespace SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrderById
{
    public sealed class GetServiceOrderByIdSpecification(Guid id)
    : ISpecification<ServiceOrder>
    {
        public Expression<Func<ServiceOrder, bool>>? Criteria => x => x.Id == id;
        public List<Expression<Func<ServiceOrder, object>>> Includes => [x => x.Customer];
        public Expression<Func<ServiceOrder, object>>? OrderBy => null;
        public Expression<Func<ServiceOrder, object>>? OrderByDescending => null;
    }
}
