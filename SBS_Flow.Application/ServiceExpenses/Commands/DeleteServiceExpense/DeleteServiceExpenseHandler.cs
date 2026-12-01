using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.ServiceExpenses.Queries.GetServiceExpenseById;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.ServiceExpenses.Commands.DeleteServiceExpense
{
    public sealed class DeleteServiceExpenseHandler(
    IRepository<ServiceExpense> serviceExpenses,
    IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteServiceExpenseCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            DeleteServiceExpenseCommand command,
            CancellationToken cancellationToken)
        {
            var specification =
                new GetServiceExpenseByIdSpecification(command.Id);

            var serviceExpense = await serviceExpenses.GetFirstOrDefaultAsync(
                specification,
                cancellationToken);

            if (serviceExpense is null)
                return OperationResult<Guid>.NotFound();

            serviceExpenses.Remove(serviceExpense);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Ok(serviceExpense.Id);
        }
    }
}
