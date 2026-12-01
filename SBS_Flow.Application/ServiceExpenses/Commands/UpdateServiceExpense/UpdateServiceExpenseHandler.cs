using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenseById;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceExpenses.Commands.UpdateServiceExpense
{
    public sealed class UpdateServiceExpenseHandler(
    IRepository<ServiceExpense> expenses,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateServiceExpenseCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            UpdateServiceExpenseCommand command,
            CancellationToken cancellationToken)
        {
            var expense = await expenses.GetFirstOrDefaultAsync(
                new GetServiceExpenseByIdSpecification(command.Id),
                cancellationToken);

            if (expense is null)
                return OperationResult<Guid>.NotFound(
                    "Despesa não encontrada.");

            expense.Update(
                command.Description,
                command.Category,
                command.Amount,
                command.IncurredAt);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Ok(expense.Id);
        }
    }
}
