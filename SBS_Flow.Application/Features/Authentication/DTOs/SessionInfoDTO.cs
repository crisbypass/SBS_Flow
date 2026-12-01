namespace SBS_Flow.Application.Features.Authentication.DTOs
{
    public sealed record SessionInfoDTO(
        string AntiForgeryCsrfToken,
        string JwtBearerToken,
        DateTimeOffset SessionCookieIssuedAt,
        DateTimeOffset SessionCookieExpiresAt);
}
