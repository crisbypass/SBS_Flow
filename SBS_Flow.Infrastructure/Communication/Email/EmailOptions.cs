using MailKit.Security;

namespace SBS_Flow.Infrastructure.Communication.Email
{
    public sealed class EmailProviderOptions
    {
        public const string SectionName = "EmailProvider";

        public string Host { get; set; } = "smtp.mail.yahoo.com";

        public int Port { get; set; } = 587;

        public string SenderAddress { get; set; } = string.Empty;

        public string SenderName { get; set; } = "SBS Flow";

        public string UserName { get; set; } = string.Empty;

        public string AppSecret { get; set; } = string.Empty;

        public SecureSocketOptions SecureSocketOptions { get; set; } = SecureSocketOptions.StartTls;
    }
}
