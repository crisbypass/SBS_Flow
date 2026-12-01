using System.Security.Claims;

namespace SBS_Flow.Infrastructure.Security.Authentication.Jwt
{
    public interface IJwtSigningManager
    {
        string CreateAccessToken(IEnumerable<Claim> claims);
    }
}
