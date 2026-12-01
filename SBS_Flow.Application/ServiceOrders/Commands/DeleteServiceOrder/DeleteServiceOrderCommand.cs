using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.ServiceOrders.Commands.DeleteServiceOrder
{
    public sealed record DeleteServiceOrderCommand(Guid Id)
    : ICommand<OperationResult<Guid>>;
}
