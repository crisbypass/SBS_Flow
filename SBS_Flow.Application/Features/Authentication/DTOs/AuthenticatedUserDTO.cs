using System.Security.Claims;

namespace SBS_Flow.Application.Features.Authentication.DTOs
{
    public sealed record AuthenticatedUserDTO(ClaimsPrincipal Principal, string JwtBearerToken, bool RememberMe);
}
