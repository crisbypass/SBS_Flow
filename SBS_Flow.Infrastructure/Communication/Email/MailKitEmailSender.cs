using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using SBS_Flow.Application.Abstractions.Communication.Email;

namespace SBS_Flow.Infrastructure.Communication.Email
{
    public sealed class MailKitEmailSender : IEmailSender
    {
        private readonly EmailProviderOptions _options;
        public MailKitEmailSender(IOptions<EmailProviderOptions> options)
        {
            ArgumentNullException.ThrowIfNull(options);

            _options = options.Value;
        }
        public async Task SendAsync(
            string recipient,
            string subject,
            string htmlBody,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(recipient);
            ArgumentException.ThrowIfNullOrWhiteSpace(subject);
            ArgumentException.ThrowIfNullOrWhiteSpace(htmlBody);

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _options.SenderName,
                    _options.SenderAddress));

            message.To.Add(MailboxAddress.Parse(recipient));

            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = htmlBody
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                _options.Host,
                _options.Port,
                _options.SecureSocketOptions,
                cancellationToken);

            await client.AuthenticateAsync(
                _options.UserName,
                _options.AppSecret,
                cancellationToken);

            await client.SendAsync(message, cancellationToken);

            await client.DisconnectAsync(true, cancellationToken);
        }
    }
}
