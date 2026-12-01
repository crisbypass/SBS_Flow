using SBS_Flow.Application.Features.Authentication.DTOs;

namespace SBS_Flow.Application.Abstractions.Security.Authentication
{
    public interface IAccessTokenService
    {
        Task<AccessTokenDTO> CreateAsync(
            string userId,
            CancellationToken cancellationToken = default);
    }
}
