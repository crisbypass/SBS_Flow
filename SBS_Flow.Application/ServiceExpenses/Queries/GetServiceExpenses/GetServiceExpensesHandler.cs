using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceExpenses.DTOs;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenses
{
    public sealed class GetServiceExpensesHandler(IRepository<ServiceExpense> expenses)
    : IQueryHandler<GetServiceExpensesQuery, OperationResult<PagedResult<ServiceExpenseDTO>>>
    {
        public async ValueTask<OperationResult<PagedResult<ServiceExpenseDTO>>> Handle(
            GetServiceExpensesQuery query,
            CancellationToken cancellationToken)
        {
            var page = await expenses.GetPagedAsync(
                new GetServiceExpensesSpecification(query.Parameters.Id),                
                query.Parameters.Page,
                query.Parameters.PageSize,
                cancellationToken);

            var result = new PagedResult<ServiceExpenseDTO>(
                [.. page.Items.Select(x => new ServiceExpenseDTO(
                    x.Id,
                    x.ServiceOrderId,
                    x.Description,
                    x.Category,
                    x.Amount,
                    x.IncurredAt))],
                page.Page,
                page.PageSize,
                page.TotalCount);

            return OperationResult<PagedResult<ServiceExpenseDTO>>.Ok(result);
        }
    }
}
