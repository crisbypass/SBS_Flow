using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Features.Authentication.DTOs;
using System.Security.Claims;

namespace SBS_Flow.Web.Extensions
{
    public static class HttpContextExtensions
    {
        public static async Task<SessionInfoDTO> SignInAndCreateIdentitySessionAsync(
            this HttpContext context,
            AuthenticatedUserDTO user,
            ISessionInfoProvider infoProvider,
            CancellationToken cancellationToken = default
            )
        {
            (ClaimsPrincipal principal, string bearerToken, bool rememberMe) = user;

            ArgumentNullException.ThrowIfNull(bearerToken);
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(principal);
            ArgumentNullException.ThrowIfNull(infoProvider);

            await context.SignInAsync(
                IdentityConstants.ApplicationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = rememberMe
                });

            return await infoProvider.GetCurrentAsync(bearerToken, cancellationToken)
                ?? throw new InvalidOperationException("Session information was not initialized.");
        }
        public static async Task<SessionInfoDTO> RenewIdentitySessionAsync(
            this HttpContext context,
            AuthenticatedUserDTO user,
            ISessionInfoProvider infoProvider,
            CancellationToken cancellationToken = default
            )
        {
            string bearerToken = user.JwtBearerToken;

            ArgumentNullException.ThrowIfNull(bearerToken);
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(infoProvider);

            return await infoProvider.GetCurrentAsync(bearerToken, cancellationToken)
                ?? throw new InvalidOperationException("Session information was not initialized.");
        }
        public static async Task SignOutSessionAsync(
            this HttpContext context,
            string? scheme,
            CancellationToken cancellationToken = default
            )
        {
            ArgumentNullException.ThrowIfNull(context);
            cancellationToken.ThrowIfCancellationRequested();

            await context.SignOutAsync(scheme);
        }
    }
}
