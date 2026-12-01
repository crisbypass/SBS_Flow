using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Features.Authentication.DTOs;

namespace SBS_Flow.Infrastructure.Security.Authentication.Identity
{
    public sealed class IdentitySessionInfoProvider : ISessionInfoProvider
    {
        private PendingSessionInfo? _pendingSessionInfo;
        public Task<SessionInfoDTO?> GetCurrentAsync(string bearerToken, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (_pendingSessionInfo is { } pending)
            {
                return Task.FromResult<SessionInfoDTO?>(
                    new SessionInfoDTO(null!, bearerToken, pending.IssuedAt, pending.ExpiresAt));
            }

            return Task.FromResult<SessionInfoDTO?>(new SessionInfoDTO(null!, bearerToken, default, default));
        }
        public Task SetPendingAsync(PendingSessionInfo pending,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (pending.Principal.Identity is not { IsAuthenticated: true })
                return Task.CompletedTask;

            _pendingSessionInfo = pending;

            return Task.CompletedTask;
        }
        public Task<PendingSessionInfo?> CheckPendingAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(_pendingSessionInfo);
        }
        public Task<SessionInfoDTO> TakeAsync(
            string csrfToken,
            string bearerToken,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (_pendingSessionInfo is not { } pending)
                throw new InvalidOperationException(
                    "There is no pending session information.");

            _pendingSessionInfo = null;

            return Task.FromResult(
                new SessionInfoDTO(csrfToken, bearerToken, pending.IssuedAt, pending.ExpiresAt));
        }
    }
}
