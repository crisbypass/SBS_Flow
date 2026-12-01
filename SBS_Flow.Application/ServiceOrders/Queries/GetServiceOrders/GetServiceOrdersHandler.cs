using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceOrders.DTOs;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrders
{
    public sealed class GetServiceOrdersHandler(IRepository<ServiceOrder> orders)
    : IQueryHandler<GetServiceOrdersQuery, OperationResult<PagedResult<ServiceOrderDTO>>>
    {
        public async ValueTask<OperationResult<PagedResult<ServiceOrderDTO>>> Handle(
            GetServiceOrdersQuery query,
            CancellationToken cancellationToken)
        {
            var page = await orders.GetPagedAsync(
                new GetServiceOrdersSpecification(query.Parameters.Id),
                query.Parameters.Page,
                query.Parameters.PageSize,
                cancellationToken);

            var result = new PagedResult<ServiceOrderDTO>(
                [.. page.Items.Select(x => new ServiceOrderDTO(
                    x.Id,
                    x.Number,
                    x.CustomerId,
                    x.Customer.Name,
                    x.Description,
                    x.Location,
                    x.CreatedAt,
                    x.ScheduledAt,
                    x.CompletedAt,
                    x.Status,
                    x.EstimatedAmount,
                    x.FinalAmount
                ))],
                page.Page,
                page.PageSize,
                page.TotalCount);

            return OperationResult<PagedResult<ServiceOrderDTO>>.Ok(result);
        }
    }
}
