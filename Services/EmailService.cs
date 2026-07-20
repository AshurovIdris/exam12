using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace LibrarySystem.API.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = htmlBody };
            message.Body = builder.ToMessageBody();

            try
            {
                using var client = new SmtpClient();
                await client.ConnectAsync(
                    _emailSettings.SmtpServer,
                    _emailSettings.SmtpPort,
                    _emailSettings.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);

                await client.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Do not let email failures break core flows (e.g. registration).
                _logger.LogError(ex, "Failed to send email to {ToEmail}", toEmail);
            }
        }

        public async Task SendVerificationCodeAsync(string toEmail, string fullName, string code)
        {
            var subject = "Your Library System Verification Code";
            var htmlBody = $@"
                <div style='font-family: Arial, sans-serif;'>
                    <h2>Hello {fullName},</h2>
                    <p>Your verification code is:</p>
                    <h1 style='letter-spacing: 4px;'>{code}</h1>
                    <p>This code will expire in 15 minutes. If you did not request this, please ignore this email.</p>
                    <br/>
                    <p>— Library System</p>
                </div>";

            await SendEmailAsync(toEmail, subject, htmlBody);
        }
    }
}
