using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Customers.DTOs;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.Customers.Queries.GetCustomerById
{
    public sealed class GetCustomerByIdHandler(
    IRepository<Customer> customers)
    : IQueryHandler<GetCustomerByIdQuery,
        OperationResult<CustomerDTO>>
    {
        public async ValueTask<OperationResult<CustomerDTO>> Handle(
            GetCustomerByIdQuery query,
            CancellationToken cancellationToken)
        {
            var customer = await customers.GetFirstOrDefaultAsync(
                new GetCustomerByIdSpecification(query.Id), cancellationToken);

            if (customer is null)
                return OperationResult<CustomerDTO>.NotFound(
                    "Cliente não encontrado.");

            var result = new CustomerDTO(
                customer.Id,
                customer.Name,
                customer.Phone,
                customer.Email,
                customer.CreatedAt);

            return OperationResult<CustomerDTO>.Ok(result);
        }
    }
}
