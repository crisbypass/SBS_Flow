using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Customers.DTOs;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.Customers.Queries.GetCustomers
{
    public sealed class GetCustomersHandler(IRepository<Customer> customers)
    : IQueryHandler<GetCustomersQuery, OperationResult<PagedResult<CustomerDTO>>>
    {
        public async ValueTask<OperationResult<PagedResult<CustomerDTO>>> Handle(
            GetCustomersQuery query,
            CancellationToken cancellationToken)
        {
            var specification = new GetCustomersSpecification();

            var page = await customers.GetPagedAsync(
                specification,
                query.Parameters.Page,
                query.Parameters.PageSize,
                cancellationToken);

            var result = new PagedResult<CustomerDTO>(
                [.. page.Items.Select(x => new CustomerDTO(
                    x.Id,
                    x.Name,
                    x.Phone,
                    x.Email,
                    x.CreatedAt
                ))],
                page.Page,
                page.PageSize,
                page.TotalCount);

            return OperationResult<PagedResult<CustomerDTO>>.Ok(result);
        }
    }
}
