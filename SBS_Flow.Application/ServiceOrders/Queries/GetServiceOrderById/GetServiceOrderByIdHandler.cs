using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceOrders.DTOs;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrderById
{
    public sealed class GetServiceOrderByIdHandler(IRepository<ServiceOrder> orders)
     : IQueryHandler<GetServiceOrderByIdQuery, OperationResult<ServiceOrderDTO>>
    {
        public async ValueTask<OperationResult<ServiceOrderDTO>> Handle(
            GetServiceOrderByIdQuery query,
            CancellationToken cancellationToken)
        {
            var specification = new GetServiceOrderByIdSpecification(query.Id);

            var order = await orders.GetFirstOrDefaultAsync(
                specification,
                cancellationToken);

            if (order is null)
                return OperationResult<ServiceOrderDTO>.NotFound(
                    "Ordem de serviço não encontrada.");

            var result = new ServiceOrderDTO(
                order.Id,
                order.Number,
                order.CustomerId,
                order.Customer.Name,
                order.Description,
                order.Location,
                order.CreatedAt,
                order.ScheduledAt,
                order.CompletedAt,
                order.Status,
                order.EstimatedAmount,
                order.FinalAmount);

            return OperationResult<ServiceOrderDTO>.Ok(result);
        }
    }
}
