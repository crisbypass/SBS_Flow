using Mediator;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Features.Authentication.DTOs;

namespace SBS_Flow.Application.Features.Authentication.Commands.Jwt.CreateAccessToken
{
    public sealed class CreateAccessTokenCommandHandler(IAccessTokenService accessTokenService)
        : ICommandHandler<CreateAccessTokenCommand, OperationResult<AccessTokenDTO>>
    {
        public async ValueTask<OperationResult<AccessTokenDTO>> Handle(
            CreateAccessTokenCommand command,
            CancellationToken cancellationToken)
        {
            var accessToken = await accessTokenService.CreateAsync(
                command.UserId,
                cancellationToken);

            return OperationResult<AccessTokenDTO>.Ok(accessToken);
        }
    }
}
