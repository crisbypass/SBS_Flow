using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Customers.Queries.GetCustomerById;
using SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrders;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.Customers.Commands.DeleteCustomer
{
    public sealed class DeleteCustomerHandler(
    IRepository<Customer> customers,
    IRepository<ServiceOrder> serviceOrders,
    IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteCustomerCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            DeleteCustomerCommand command,
            CancellationToken cancellationToken)
        {
            var specification = new GetCustomerByIdSpecification(command.Id);

            var customer = await customers.GetFirstOrDefaultAsync(
                specification,
                cancellationToken);

            if (customer is null)
                return OperationResult<Guid>.NotFound();

            var serviceOrdersSpecification =
                new GetServiceOrdersSpecification(customer.Id);

            var serviceOrder = await serviceOrders.GetFirstOrDefaultAsync(
                serviceOrdersSpecification,
                cancellationToken);

            if (serviceOrder is not null)
                return OperationResult<Guid>.Conflict();

            customers.Remove(customer);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Ok(customer.Id);
        }
    }
}
