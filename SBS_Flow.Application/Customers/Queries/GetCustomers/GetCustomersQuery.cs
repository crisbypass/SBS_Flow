using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Customers.DTOs;

namespace SBS_Flow.Application.Customers.Queries.GetCustomers
{
    public sealed record GetCustomersQuery(
    PaginationParameters Parameters)
    : IQuery<OperationResult<PagedResult<CustomerDTO>>>;
}
