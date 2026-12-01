using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.ServiceExpenses.Commands.CreateServiceExpense
{
    public sealed record CreateServiceExpenseCommand(
    Guid ServiceOrderId,
    string Description,
    string Category,
    decimal Amount,
    DateTimeOffset IncurredAt)
    : ICommand<OperationResult<Guid>>;
}
