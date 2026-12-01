using Mediator;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.PasswordRecovery.ResetPassword
{
    public sealed record ResetPasswordCommand(
    string Email,
    string Token,
    string NewPassword) : ICommand<OperationResult<Unit>>;
}
