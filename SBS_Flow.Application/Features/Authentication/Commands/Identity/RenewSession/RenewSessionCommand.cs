using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Features.Authentication.DTOs;
using System.Security.Claims;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.RenewSession
{
    public sealed record RenewSessionCommand(
        ClaimsPrincipal Principal,
        bool RememberMe
        ) : ICommand<OperationResult<AuthenticatedUserDTO>>;
}
