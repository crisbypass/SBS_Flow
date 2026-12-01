namespace SBS_Flow.Application.Abstractions.Security.Authentication
{
    public interface IPasswordResetTokenService
    {
        Task<string?> GenerateAsync(
        string email,
        CancellationToken cancellationToken = default);

        Task<PasswordResetResult> ResetAsync(
            string email,
            string token,
            string newPassword,
            CancellationToken cancellationToken = default);
    }
}
