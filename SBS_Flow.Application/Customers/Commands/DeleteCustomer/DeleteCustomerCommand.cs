using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.Customers.Commands.DeleteCustomer
{
    public sealed record DeleteCustomerCommand(Guid Id)
    : ICommand<OperationResult<Guid>>;
}
