using System.Net.Mail;
using System.Net;

namespace CRM_Travel_Agent.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string body);
        Task ProcessIncomingEmailAsync(string from, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly IMessagingService _messagingService;
        private readonly IConfiguration _configuration;

        public EmailService(IMessagingService messagingService, IConfiguration configuration)
        {
            _messagingService = messagingService;
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var smtpHost = _configuration["Email:SmtpHost"];
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
                var smtpUser = _configuration["Email:SmtpUser"];
                var smtpPassword = _configuration["Email:SmtpPassword"];
                var fromEmail = _configuration["Email:FromEmail"];

                if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUser))
                    return false;

                using var smtpClient = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUser, smtpPassword),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail ?? smtpUser),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(to);

                await smtpClient.SendMailAsync(mailMessage);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task ProcessIncomingEmailAsync(string from, string subject, string body)
        {
            try
            {
                var message = new IncomingMessage
                {
                    Source = Models.MessageSource.Email,
                    SenderEmail = from,
                    SenderName = ExtractNameFromEmail(from),
                    Subject = subject,
                    Content = body,
                    ReceivedAt = DateTime.UtcNow
                };

                await _messagingService.ProcessIncomingMessageAsync(message);
            }
            catch (Exception)
            {
                // Log error
            }
        }

        private string ExtractNameFromEmail(string email)
        {
            // Extract name from email address
            var atIndex = email.IndexOf('@');
            if (atIndex > 0)
            {
                return email.Substring(0, atIndex).Replace(".", " ");
            }
            return email;
        }
    }
}
