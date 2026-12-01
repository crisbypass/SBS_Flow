using Mediator;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.PasswordRecovery.ResetPassword
{
    public sealed class ResetPasswordCommandHandler
        : ICommandHandler<ResetPasswordCommand, OperationResult<Unit>>
    {
        private readonly IPasswordResetTokenService _tokenService;

        public ResetPasswordCommandHandler(
            IPasswordResetTokenService tokenService)
        {
            ArgumentNullException.ThrowIfNull(tokenService);
            _tokenService = tokenService;
        }

        public async ValueTask<OperationResult<Unit>> Handle(
            ResetPasswordCommand command,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(command);
            cancellationToken.ThrowIfCancellationRequested();

            var result = await _tokenService.ResetAsync(
                command.Email,
                command.Token,
                command.NewPassword,
                cancellationToken);

            if (!result.Succeeded)
            {
                return OperationResult<Unit>.BadRequest(
                    new Dictionary<string, string[]>
                    {
                        ["Token"] =
                        [
                            "Não foi possível redefinir a senha. Verifique o token e tente novamente."
                        ]
                    });
            }

            return OperationResult<Unit>.NoContent();
        }
    }
}
