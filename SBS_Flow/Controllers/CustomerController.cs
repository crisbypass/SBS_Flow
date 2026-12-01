using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Customers.Commands.CreateCustomer;
using SBS_Flow.Application.Customers.Commands.DeleteCustomer;
using SBS_Flow.Application.Customers.Commands.UpdateCustomer.SBS_Flow.Application.Customers.Commands.UpdateCustomer;
using SBS_Flow.Application.Customers.DTOs;
using SBS_Flow.Application.Customers.Queries.GetCustomerById;
using SBS_Flow.Application.Customers.Queries.GetCustomers;
using SBS_Flow.Web.Results;

namespace SBS_Flow.Web.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = "BearerToken")]
    public sealed class CustomersController(IMediator mediator, ILogger<CustomersController> logger)
    : ControllerBase
    {

        [HttpGet("{id:guid}")]
        public async Task<Operation<CustomerDTO>> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetCustomerByIdQuery(id), cancellationToken);

            logger.LogInformation($"Customer consultado -> {result.Data}");

            return new(result);
        }

        [HttpGet]
        public async Task<Operation<PagedResult<CustomerDTO>>> GetCustomers(
            [FromQuery] PaginationParameters parameters,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetCustomersQuery(parameters), cancellationToken);

            logger.LogInformation($"Customers consultados -> {result.Data}");

            return new(result);
        }

        [HttpPost]
        public async Task<Operation<Guid>> Create([FromBody] CreateCustomerCommand command,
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

            logger.LogInformation($"Customer criado -> {result.Data}");

            return new(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<Operation<Guid>> Update(
            Guid id,
            [FromBody] UpdateCustomerCommand command,
            CancellationToken cancellationToken)
        {
            command = command with { Id = id };

            var result = await mediator.Send(command, cancellationToken);

            if (result.Code == OperationResultCode.Ok)
            {
                logger.LogInformation(
                    "Customer atualizado -> {CustomerId}",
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
                new DeleteCustomerCommand(id),
                cancellationToken);

            if (result.Code == OperationResultCode.Ok)
            {
                logger.LogInformation(
                    "Customer excluído -> {CustomerId}",
                    id);
            }

            return new(result);
        }
    }
}
