using Mediator;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Application.Customers.Commands.CreateCustomer
{
    public sealed class CreateCustomerHandler(
    IRepository<Customer> customers,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateCustomerCommand, OperationResult<Guid>>
    {
        public async ValueTask<OperationResult<Guid>> Handle(
            CreateCustomerCommand command,
            CancellationToken cancellationToken)
        {
            var customer = new Customer(
                command.Name,
                command.Phone,
                command.Email);

            await customers.AddAsync(customer, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<Guid>.Created(customer.Id);
        }
    }
}
