using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceExpenses.DTOs;

namespace SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenseById
{
    public sealed record GetServiceExpenseByIdQuery(Guid Id)
    : IQuery<OperationResult<ServiceExpenseDTO>>;
}
