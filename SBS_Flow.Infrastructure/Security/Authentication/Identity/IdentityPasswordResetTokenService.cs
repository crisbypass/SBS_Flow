using Microsoft.AspNetCore.Identity;
using SBS_Flow.Application.Abstractions.Security.Authentication;

namespace SBS_Flow.Infrastructure.Security.Authentication.Identity
{
    public sealed class IdentityPasswordResetTokenService
    : IPasswordResetTokenService
    {
        private readonly UserManager<AppUser> _userManager;
        public IdentityPasswordResetTokenService(
            UserManager<AppUser> userManager)
        {
            ArgumentNullException.ThrowIfNull(userManager);

            _userManager = userManager;
        }

        public async Task<string?> GenerateAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);

            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
                return null;

            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        public async Task<PasswordResetResult> ResetAsync(
            string email,
            string token,
            string newPassword,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(token);
            ArgumentException.ThrowIfNullOrWhiteSpace(newPassword);

            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
                return new PasswordResetResult(false);

            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                newPassword);

            return new PasswordResetResult(result.Succeeded);
        }
    }
}
