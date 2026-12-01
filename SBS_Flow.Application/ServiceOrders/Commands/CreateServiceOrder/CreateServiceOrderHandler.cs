using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Customers.Queries.GetCustomerById;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceOrders.Commands.CreateServiceOrder
{
    public sealed class CreateServiceOrderHandler(
    IRepository<Customer> customers,
    IRepository<ServiceOrder> orders,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateServiceOrderCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            CreateServiceOrderCommand command,
            CancellationToken cancellationToken)
        {
            var customer = await customers.GetFirstOrDefaultAsync(
                new GetCustomerByIdSpecification(command.CustomerId),
                cancellationToken);

            if (customer is null)
                return OperationResult<Guid>.NotFound(
                    "Cliente não encontrado.");

            var number = $"OS-{DateTime.UtcNow:yyyyMMdd}-" +
                         Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

            var order = new ServiceOrder(
                number,
                command.CustomerId,
                command.Description,
                command.Location,
                command.ScheduledAt,
                command.EstimatedAmount);

            await orders.AddAsync(order, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Created(order.Id);
        }
    }
}
