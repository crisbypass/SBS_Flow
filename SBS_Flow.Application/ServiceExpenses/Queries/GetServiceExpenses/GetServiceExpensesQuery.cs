using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceExpenses.DTOs;

namespace SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenses
{
    public sealed record GetServiceExpensesQuery(
    PaginationParameters Parameters)
    : IQuery<OperationResult<PagedResult<ServiceExpenseDTO>>>;
}
