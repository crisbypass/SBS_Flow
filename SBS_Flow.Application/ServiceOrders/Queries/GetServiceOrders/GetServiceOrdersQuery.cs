using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceOrders.DTOs;

namespace SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrders
{
    public sealed record GetServiceOrdersQuery(
    PaginationParameters Parameters)
    : IQuery<OperationResult<PagedResult<ServiceOrderDTO>>>;
}
