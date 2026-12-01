using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.ServiceExpenses.Commands.UpdateServiceExpense
{
    public sealed record UpdateServiceExpenseCommand(
        Guid Id,
        string Description,
        string Category,
        decimal Amount,
        DateTimeOffset IncurredAt)
        : ICommand<OperationResult<Guid>>;
}
