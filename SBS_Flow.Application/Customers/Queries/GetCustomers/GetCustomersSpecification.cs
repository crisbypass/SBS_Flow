using SBS_Flow.Application.Common.Specifications;
using SBS_Flow.Domain.Entities;
using System.Linq.Expressions;

namespace SBS_Flow.Application.Customers.Queries.GetCustomers
{
    public sealed class GetCustomersSpecification
    : ISpecification<Customer>
    {
        public Expression<Func<Customer, bool>>? Criteria => null;
        public List<Expression<Func<Customer, object>>> Includes => [];
        public Expression<Func<Customer, object>>? OrderBy => x => x.Name;
        public Expression<Func<Customer, object>>? OrderByDescending => null;
        public bool AsNoTracking => true;
    }
}
