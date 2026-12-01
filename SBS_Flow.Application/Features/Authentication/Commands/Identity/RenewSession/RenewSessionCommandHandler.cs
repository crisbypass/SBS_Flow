using Mediator;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Features.Authentication.DTOs;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.RenewSession
{
    public sealed class RenewSessionCommandHandler(
    IUserAuthenticationService authenticationService)
    : ICommandHandler<RenewSessionCommand, OperationResult<AuthenticatedUserDTO>>
    {
        public async ValueTask<OperationResult<AuthenticatedUserDTO>> Handle(
            RenewSessionCommand command,
            CancellationToken cancellationToken)
        {
            var result = await authenticationService.RenewAsync(
                command.Principal,
                command.RememberMe,
                cancellationToken);

            return result is null
                ? OperationResult<AuthenticatedUserDTO>.Unauthorized(
                    "Usuário não autorizado.")
                : OperationResult<AuthenticatedUserDTO>.Ok(result);
        }
    }
}
