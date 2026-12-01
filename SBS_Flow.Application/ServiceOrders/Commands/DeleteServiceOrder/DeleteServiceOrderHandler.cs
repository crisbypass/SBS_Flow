using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenses;
using SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrderById;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceOrders.Commands.DeleteServiceOrder
{
    public sealed class DeleteServiceOrderHandler(
    IRepository<ServiceOrder> serviceOrders,
    IRepository<ServiceExpense> serviceExpenses,
    IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteServiceOrderCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            DeleteServiceOrderCommand command,
            CancellationToken cancellationToken)
        {
            var specification = new GetServiceOrderByIdSpecification(command.Id);

            var serviceOrder = await serviceOrders.GetFirstOrDefaultAsync(
                specification,
                cancellationToken);

            if (serviceOrder is null)
                return OperationResult<Guid>.NotFound();

            var expensesSpecification =
                new GetServiceExpensesSpecification(serviceOrder.Id);

            var expense = await serviceExpenses.GetFirstOrDefaultAsync(
                expensesSpecification,
                cancellationToken);

            if (expense is not null)
                return OperationResult<Guid>.Conflict();

            serviceOrders.Remove(serviceOrder);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Ok(serviceOrder.Id);
        }
    }
}
