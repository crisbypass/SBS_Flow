using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.Customers.Commands.UpdateCustomer
{
    namespace SBS_Flow.Application.Customers.Commands.UpdateCustomer
    {
        public sealed record UpdateCustomerCommand(
            Guid Id,
            string Name,
            string Phone,
            string Email) : ICommand<OperationResult<Guid>>;
    }
}
