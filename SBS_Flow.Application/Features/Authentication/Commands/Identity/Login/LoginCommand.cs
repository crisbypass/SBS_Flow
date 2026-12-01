using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Features.Authentication.DTOs;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.Login
{
    public sealed record LoginCommand(
    string Email,
    string Password,
    bool RememberMe
) : ICommand<OperationResult<AuthenticatedUserDTO>>;
}
