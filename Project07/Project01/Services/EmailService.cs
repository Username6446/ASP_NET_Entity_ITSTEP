using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;

namespace Project01.Services
{
    public class EmailService : IEmailSender
    {
        private readonly string? _from;
        private readonly SmtpClient? _smtpClient;

        public EmailService(IConfiguration configuration)
        {
            var settings = configuration.GetSection("EmailSettings");

            _from = settings["From"];
            string? password = settings["Password"];
            string host = settings["Host"] ?? "smtp.gmail.com";
            int port = int.TryParse(settings["Port"], out int p) ? p : 587;

            if (!string.IsNullOrEmpty(_from) && !string.IsNullOrEmpty(password))
            {
                _smtpClient = new SmtpClient(host, port)
                {
                    Credentials = new NetworkCredential(_from, password),
                    EnableSsl = true
                };
            }
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            if (_smtpClient == null || string.IsNullOrEmpty(_from))
            {
                return;
            }

            var message = new MailMessage();
            message.From = new MailAddress(_from);
            message.To.Add(email);
            message.Subject = subject;
            message.Body = htmlMessage;
            message.IsBodyHtml = true;

            await _smtpClient.SendMailAsync(message);
        }
    }
}
