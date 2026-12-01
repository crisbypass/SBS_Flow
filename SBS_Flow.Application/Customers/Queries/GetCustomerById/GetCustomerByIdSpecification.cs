using SBS_Flow.Application.Common.Specifications;
using SBS_Flow.Domain.Entities;
using System.Linq.Expressions;

namespace SBS_Flow.Application.Customers.Queries.GetCustomerById
{
    public sealed class GetCustomerByIdSpecification(Guid id)
    : ISpecification<Customer>
    {
        public Expression<Func<Customer, bool>>? Criteria => x => x.Id == id;
        public List<Expression<Func<Customer, object>>> Includes => [];
        public Expression<Func<Customer, object>>? OrderBy => null;
        public Expression<Func<Customer, object>>? OrderByDescending => null;
    }
}
