using Mediator;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.PasswordRecovery.ForgotPassword
{
    public sealed record ForgotPasswordCommand(
    string Email) : ICommand;
}
