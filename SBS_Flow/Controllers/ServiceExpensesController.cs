using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceExpenses.Commands.CreateServiceExpense;
using SBS_Flow.Application.ServiceExpenses.Commands.DeleteServiceExpense;
using SBS_Flow.Application.ServiceExpenses.Commands.UpdateServiceExpense;
using SBS_Flow.Application.ServiceExpenses.DTOs;
using SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenseById;
using SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenses;
using SBS_Flow.Web.Results;

namespace SBS_Flow.Web.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = "BearerToken")]
    public sealed class ServiceExpensesController(IMediator mediator, ILogger<ServiceExpensesController> logger)
    : ControllerBase
    {
        [HttpGet("{id:guid}")]
        public async Task<Operation<ServiceExpenseDTO>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetServiceExpenseByIdQuery(id), cancellationToken);

            logger.LogInformation($"ServiceExpense consultada -> {result.Data}");

            return new(result);
        }

        [HttpGet]
        public async Task<Operation<PagedResult<ServiceExpenseDTO>>> GetServiceExpenses(
            [FromQuery] PaginationParameters parameters,
            CancellationToken cancellationToken = default)
        {
            var result = await mediator.Send(new GetServiceExpensesQuery(parameters), cancellationToken);

            logger.LogInformation($"ServiceExpenses consultadas -> {result.Data}");

            return new(result);
        }

        [HttpPost]
        public async Task<Operation<Guid>> Create([FromBody] CreateServiceExpenseCommand command,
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

            logger.LogInformation($"ServiceExpense criada -> {result.Data}");

            return new(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<Operation<Guid>> Update(
            Guid id,
            [FromBody] UpdateServiceExpenseCommand command,
            CancellationToken cancellationToken)
        {
            command = command with { Id = id };

            var result = await mediator.Send(command, cancellationToken);

            if (result.Code == OperationResultCode.Ok)
            {
                logger.LogInformation(
                    "ServiceExpense atualizada -> {ServiceExpenseId}",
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
                new DeleteServiceExpenseCommand(id),
                cancellationToken);

            if (result.Code == OperationResultCode.Ok)
            {
                logger.LogInformation(
                    "ServiceExpense excluída -> {ServiceExpenseId}",
                    id);
            }

            return new(result);
        }
    }
}
