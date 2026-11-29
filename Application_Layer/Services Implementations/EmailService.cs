using Application_Layer.EmailSettings;
using Application_Layer.Services_Contracts;
using Domain_Layer.Common;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Application_Layer.Services_Implementations
{
    public class EmailService(IOptions<EmailSettings.EmailSettings> options) : IEmailService
    {
        private readonly IOptions<EmailSettings.EmailSettings> _options = options;

        public void SendEmail(Email email)
        {
            var settings = _options.Value;

            var mail = new MimeMessage();

            mail.From.Add(new MailboxAddress(
                settings.DisplayName,
                settings.EMail));

            mail.To.Add(MailboxAddress.Parse(email.To));

            mail.Subject = email.Subject;

            var bodyBuilder = new BodyBuilder
            {
                TextBody = email.Body
            };

            mail.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();

            smtp.Connect(
                settings.Host,
                settings.Port,
                SecureSocketOptions.StartTls);

            smtp.Authenticate(
                settings.EMail,
                settings.Password);

            smtp.Send(mail);

            smtp.Disconnect(true);
        }
    }
}