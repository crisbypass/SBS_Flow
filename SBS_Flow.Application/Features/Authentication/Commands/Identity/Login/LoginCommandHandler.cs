using Mediator;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Features.Authentication.DTOs;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.Login
{
    public sealed class LoginCommandHandler(
    IUserAuthenticationService authenticationService)
    : ICommandHandler<LoginCommand, OperationResult<AuthenticatedUserDTO>>
    {
        public async ValueTask<OperationResult<AuthenticatedUserDTO>> Handle(
            LoginCommand command,
            CancellationToken cancellationToken)
        {
            var result = await authenticationService.AuthenticateAsync(
                command.Email,
                command.Password,
                command.RememberMe,
                cancellationToken);

            return result is null
                ? OperationResult<AuthenticatedUserDTO>.Unauthorized(
                    "E-mail ou senha inválidos.")
                : OperationResult<AuthenticatedUserDTO>.Ok(result);
        }
    }
}
