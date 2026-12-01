using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrderById;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceExpenses.Commands.CreateServiceExpense
{
    public sealed class CreateServiceExpenseHandler(
    IRepository<ServiceOrder> orders,
    IRepository<ServiceExpense> expenses,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateServiceExpenseCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            CreateServiceExpenseCommand command,
            CancellationToken cancellationToken)
        {
            var order = await orders.GetFirstOrDefaultAsync(
                new GetServiceOrderByIdSpecification(command.ServiceOrderId),
                cancellationToken);

            if (order is null)
                return OperationResult<Guid>.NotFound(
                    "Ordem de serviço não encontrada.");

            var expense = new ServiceExpense(
                command.ServiceOrderId,
                command.Description,
                command.Category,
                command.Amount,
                command.IncurredAt);

            await expenses.AddAsync(expense, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Created(expense.Id);
        }
    }
}
