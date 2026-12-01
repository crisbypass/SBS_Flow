using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.ServiceOrders.Commands.CreateServiceOrder
{
    public sealed record CreateServiceOrderCommand(
    Guid CustomerId,
    string Description,
    string? Location,
    DateTimeOffset? ScheduledAt,
    decimal EstimatedAmount) : ICommand<OperationResult<Guid>>;
}
