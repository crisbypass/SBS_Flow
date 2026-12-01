using Mediator;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Features.Authentication.DTOs;

namespace SBS_Flow.Application.Features.Authentication.Commands.Jwt.CreateAccessToken
{
    public sealed record CreateAccessTokenCommand(string UserId)
        : ICommand<OperationResult<AccessTokenDTO>>;
}
