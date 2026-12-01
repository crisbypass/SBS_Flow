using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SBS_Flow.Infrastructure.Communication.Email;

namespace SBS_Flow.Tests.Communication.Email
{
    public sealed class EmailSenderTests
    {
        [Fact]
        [Trait("Category", "Integration")]
        public async Task Should_send_email_through_yahoo_smtp()
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<EmailSenderTests>()
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var options = configuration
                .GetSection(EmailProviderOptions.SectionName)
                .Get<EmailProviderOptions>()
                ?? throw new InvalidOperationException(
                    "EmailProvider configuration was not found.");

            var validator = new EmailOptionsValidator();

            var validationResult = validator.Validate(
                Options.DefaultName,
                options);

            if (validationResult.Failed)
            {
                throw new InvalidOperationException(
                    string.Join(
                        Environment.NewLine,
                        validationResult.Failures));
            }

            var sender = new MailKitEmailSender(
                Options.Create(options));

            await sender.SendAsync(
                options.SenderAddress,
                "SBS Flow - Teste de integração",
                """
            <html>
                <body>
                    <h2>SBS Flow</h2>
                    <p>Teste de envio de e-mail realizado com sucesso.</p>
                    <p>Integração SMTP utilizando MailKit e Yahoo.</p>
                </body>
            </html>
            """);
        }
    }
}
