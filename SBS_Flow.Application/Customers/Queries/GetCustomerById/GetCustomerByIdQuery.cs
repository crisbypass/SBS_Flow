using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Customers.DTOs;

namespace SBS_Flow.Application.Customers.Queries.GetCustomerById
{
    public sealed record GetCustomerByIdQuery(Guid Id)
    : IQuery<OperationResult<CustomerDTO>>;
}
