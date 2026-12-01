using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.ServiceExpenses.Commands.DeleteServiceExpense
{
    public sealed record DeleteServiceExpenseCommand(Guid Id)
    : ICommand<OperationResult<Guid>>;
}
