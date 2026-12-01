using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrderById;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceOrders.Commands.UpdateServiceOrder
{
    public sealed class UpdateServiceOrderHandler(
            IRepository<ServiceOrder> orders,
            IUnitOfWork unitOfWork)
            : ICommandHandler<UpdateServiceOrderCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            UpdateServiceOrderCommand command,
            CancellationToken cancellationToken)
        {
            var order = await orders.GetFirstOrDefaultAsync(
                new GetServiceOrderByIdSpecification(command.Id),
                cancellationToken);

            if (order is null)
                return OperationResult<Guid>.NotFound(
                    "Ordem de serviço não encontrada.");

            order.UpdateDetails(
                command.Description,
                command.Location,
                command.ScheduledAt,
                command.EstimatedAmount);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Ok(order.Id);
        }
    }
}
