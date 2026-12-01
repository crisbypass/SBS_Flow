using SBS_Flow.Application.Features.Authentication.DTOs;
using System.Security.Claims;

namespace SBS_Flow.Application.Abstractions.Security.Authentication
{
    public interface IUserAuthenticationService
    {
        Task<AuthenticatedUserDTO?> AuthenticateAsync(
            string email,
            string password,
            bool rememberMe,
            CancellationToken cancellationToken = default);
        Task<AuthenticatedUserDTO?> RenewAsync(
            ClaimsPrincipal principal,
            bool isPersistent,
            CancellationToken cancellationToken = default);
    }
}
