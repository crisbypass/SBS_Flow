using Microsoft.AspNetCore.Identity;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Features.Authentication.DTOs;
using System.Security.Claims;

namespace SBS_Flow.Infrastructure.Security.Authentication.Identity
{
    public sealed class IdentityUserAuthenticationService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IAccessTokenService accessTokenService
        )
    : IUserAuthenticationService
    {
        public async Task<AuthenticatedUserDTO?> AuthenticateAsync(
            string email,
            string password,
            bool rememberMe,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
                return null;

            var passwordValid =
                await userManager.CheckPasswordAsync(user, password);

            if (!passwordValid)
                return null;

            var token = await accessTokenService.CreateAsync(user.Id, cancellationToken);

            return new AuthenticatedUserDTO(await signInManager.CreateUserPrincipalAsync(user), token.AccessToken, rememberMe);
        }
        public async Task<AuthenticatedUserDTO?> RenewAsync(
            ClaimsPrincipal principal,
            bool isPersistent,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (principal.Identity is not { IsAuthenticated: true })
                return null;

            var userId = userManager.GetUserId(principal);

            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var user = await userManager.FindByIdAsync(userId);

            if (user is null || await userManager.IsLockedOutAsync(user))
                return null;

            var token = await accessTokenService.CreateAsync(
                user.Id,
                cancellationToken);

            return new AuthenticatedUserDTO(
                principal,
                token.AccessToken,
                isPersistent);
        }
    }
}
