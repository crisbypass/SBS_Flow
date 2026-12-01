using Mediator;
using SBS_Flow.Application.Abstractions.Communication.Email;
using SBS_Flow.Application.Abstractions.Security.Authentication;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.PasswordRecovery.ForgotPassword
{
    public sealed class ForgotPasswordCommandHandler
    : ICommandHandler<ForgotPasswordCommand>
    {
        private readonly IPasswordResetTokenService _tokenService;
        private readonly IPasswordResetLinkBuilder _linkBuilder;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordCommandHandler(
            IPasswordResetTokenService tokenService,
            IPasswordResetLinkBuilder linkBuilder,
            IEmailSender emailSender)
        {
            ArgumentNullException.ThrowIfNull(tokenService);
            ArgumentNullException.ThrowIfNull(linkBuilder);
            ArgumentNullException.ThrowIfNull(emailSender);

            _tokenService = tokenService;
            _linkBuilder = linkBuilder;
            _emailSender = emailSender;
        }

        public async ValueTask<Unit> Handle(
            ForgotPasswordCommand command,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var token = await _tokenService.GenerateAsync(
                command.Email,
                cancellationToken);

            if (token is null)
                return Unit.Value;

            var resetLink = _linkBuilder.Build(token);

            var htmlBody = @$"
            <p>Olá!</p>
            <p>Recebemos uma solicitação para redefinir sua senha no SBS Flow.</p>
            <p>
                <a href=""{System.Net.WebUtility.HtmlEncode(resetLink)}"">
                    Redefinir minha senha
                </a>
            </p>
            <p>Se você não solicitou essa alteração, ignore esta mensagem.</p>
            ";

            await _emailSender.SendAsync(
                command.Email,
                "SBS Flow - Recuperação de senha",
                htmlBody,
                cancellationToken);

            return Unit.Value;
        }
    }
}
