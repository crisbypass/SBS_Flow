using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Customers.Commands.UpdateCustomer.SBS_Flow.Application.Customers.Commands.UpdateCustomer;
using SBS_Flow.Application.Customers.Queries.GetCustomerById;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.Customers.Commands.UpdateCustomer
{
    public sealed class UpdateCustomerHandler(
        IRepository<Customer> customers,
        IUnitOfWork unitOfWork)
        : ICommandHandler<UpdateCustomerCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            UpdateCustomerCommand command,
            CancellationToken cancellationToken)
        {
            var customer = await customers.GetFirstOrDefaultAsync(
                new GetCustomerByIdSpecification(command.Id),
                cancellationToken);

            if (customer is null)
                return OperationResult<Guid>.NotFound(
                    "Cliente não encontrado.");

            customer.Update(
                command.Name,
                command.Phone,
                command.Email);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Ok(customer.Id);
        }
    }
}
