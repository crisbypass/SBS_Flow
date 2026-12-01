using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceExpenses.DTOs;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenseById
{
    public sealed class GetServiceExpenseByIdHandler(
    IRepository<ServiceExpense> expenses)
    : IQueryHandler<
        GetServiceExpenseByIdQuery,
        OperationResult<ServiceExpenseDTO>>
    {
        public async ValueTask<OperationResult<ServiceExpenseDTO>> Handle(
            GetServiceExpenseByIdQuery query,
            CancellationToken cancellationToken)
        {
            var expense = await expenses.GetFirstOrDefaultAsync(
                new GetServiceExpenseByIdSpecification(query.Id),
                cancellationToken);

            if (expense is null)
                return OperationResult<ServiceExpenseDTO>.NotFound(
                    "Despesa não encontrada.");

            var result = new ServiceExpenseDTO(
                expense.Id,
                expense.ServiceOrderId,
                expense.Description,
                expense.Category,
                expense.Amount,
                expense.IncurredAt);

            return OperationResult<ServiceExpenseDTO>.Ok(result);
        }
    }
}
