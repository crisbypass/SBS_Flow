using Microsoft.AspNetCore.Identity;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Features.Authentication.DTOs;
using SBS_Flow.Infrastructure.Security.Authentication.Identity;
using System.Security.Claims;

namespace SBS_Flow.Infrastructure.Security.Authentication.Jwt
{
    public sealed class IdentityAccessTokenService(
    UserManager<AppUser> userManager,
    RoleManager<AppRole> roleManager,
    IJwtSigningManager jwtSigningManager)
    : IAccessTokenService
    {
        public async Task<AccessTokenDTO> CreateAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await userManager.FindByIdAsync(userId)
                ?? throw new InvalidOperationException(
                    "Usuário não encontrado.");

            var roles = await userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName!, ClaimValueTypes.String),
            };

            // Talvez seja interessante adicionar o e-mail eventualmente. Por hora, vamos desabilitar.
            //if (!string.IsNullOrWhiteSpace(user.Email))
            //    claims.Add(new Claim(ClaimTypes.Email, user.Email, ClaimValueTypes.Email));

            foreach (var roleName in roles)
            {
                var role = await roleManager.FindByNameAsync(roleName);

                if (role is null)
                    continue;

                claims.AddRange(
                    await roleManager.GetClaimsAsync(role));
            }

            var distinctClaims = claims
                .DistinctBy(claim => new
                {
                    claim.Type,
                    claim.Value
                })
                .ToList();

            var token = jwtSigningManager.CreateAccessToken(
                distinctClaims);

            return new AccessTokenDTO(token);
        }
    }
}
