using System.Security.Claims;

namespace SBS_Flow.Application.Abstractions.Security.Authentication
{
    public sealed record PendingSessionInfo(
    ClaimsPrincipal Principal,
    DateTimeOffset IssuedAt,
    DateTimeOffset ExpiresAt,
    bool IsPersistent);
}
