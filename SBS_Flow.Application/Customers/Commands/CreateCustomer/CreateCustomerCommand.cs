using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.Customers.Commands.CreateCustomer
{
    public sealed record CreateCustomerCommand(
    string Name,
    string Phone,
    string Email) : ICommand<OperationResult<Guid>>;
}
