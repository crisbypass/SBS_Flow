using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceOrders.DTOs;

namespace SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrderById
{
    public sealed record GetServiceOrderByIdQuery(Guid Id) : IQuery<OperationResult<ServiceOrderDTO>>;
}
