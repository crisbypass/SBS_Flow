using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceOrders.Commands.CreateServiceOrder;
using SBS_Flow.Application.ServiceOrders.Commands.DeleteServiceOrder;
using SBS_Flow.Application.ServiceOrders.Commands.UpdateServiceOrder;
using SBS_Flow.Application.ServiceOrders.DTOs;
using SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrderById;
using SBS_Flow.Application.ServiceOrders.Queries.GetServiceOrders;
using SBS_Flow.Web.Results;

namespace SBS_Flow.Web.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = "BearerToken")]
    public sealed class ServiceOrdersController(IMediator mediator, ILogger<CustomersController> logger)
    : ControllerBase
    {
        [HttpGet("{id:guid}")]
        public async Task<Operation<ServiceOrderDTO>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetServiceOrderByIdQuery(id), cancellationToken);

            logger.LogInformation($"ServiceOrder consultada -> {result.Data}");

            return new(result);
        }

        [HttpGet]
        public async Task<Operation<PagedResult<ServiceOrderDTO>>> GetServiceOrders(
            [FromQuery] PaginationParameters parameters,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetServiceOrdersQuery(parameters), cancellationToken);

            logger.LogInformation($"ServiceOrders consultadas -> {result.Data}");

            return new(result);
        }

        [HttpPost]
        public async Task<Operation<Guid>> Create([FromBody] CreateServiceOrderCommand command,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);

            if (result.Code == OperationResultCode.Created)
            {
                result = result with
                {
                    Location = Url.Action(
                        nameof(GetById),
                        new { id = result.Data })
                };
            }

            logger.LogInformation($"ServiceOrder criada -> {result.Data}");

            return new(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<Operation<Guid>> Update(
            Guid id,
            [FromBody] UpdateServiceOrderCommand command,
            CancellationToken cancellationToken)
        {
            command = command with { Id = id };

            var result = await mediator.Send(command, cancellationToken);

            if (result.Code == OperationResultCode.Ok)
            {
                logger.LogInformation(
                    "ServiceOrder atualizada -> {ServiceOrderId}",
                    id);
            }

            return new(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<Operation<Guid>> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new DeleteServiceOrderCommand(id),
                cancellationToken);

            if (result.Code == OperationResultCode.Ok)
            {
                logger.LogInformation(
                    "ServiceOrder excluída -> {ServiceOrderId}",
                    id);
            }

            return new(result);
        }
    }
}
