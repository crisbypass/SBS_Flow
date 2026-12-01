using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.ServiceOrders.Commands.UpdateServiceOrder
{
    public sealed record UpdateServiceOrderCommand(
        Guid Id,
        string Description,
        string? Location,
        DateTimeOffset? ScheduledAt,
        decimal EstimatedAmount)
        : ICommand<OperationResult<Guid>>;
}
