using SBS_Flow.Application.Features.Authentication.DTOs;

namespace SBS_Flow.Application.Abstractions.Security.Authentication
{
    public interface ISessionInfoProvider
    {
        Task<PendingSessionInfo?> CheckPendingAsync(CancellationToken cancellationToken = default);
        Task SetPendingAsync(PendingSessionInfo pending, CancellationToken cancellationToken = default);
        Task<SessionInfoDTO?> GetCurrentAsync(string bearerToken, CancellationToken cancellationToken = default);
        Task<SessionInfoDTO> TakeAsync(string csrfToken, string bearerToken, CancellationToken cancellationToken = default);
    }
}
