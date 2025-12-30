using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace Business_Logic_Layer
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        private void SendEmail(string toEmail, string subject, string body, bool isHtml)
        {
            var smtp = new SmtpClient(_config["SmtpSettings:Host"])
            {
                Port = int.Parse(_config["SmtpSettings:Port"]),
                Credentials = new NetworkCredential(
                    _config["SmtpSettings:Username"],
                    _config["SmtpSettings:Password"]
                ),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_config["SmtpSettings:FromEmail"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };

            mail.To.Add(toEmail);
            smtp.Send(mail);
        }

        // WELCOME EMAIL
        public void SendWelcomeEmail(string toEmail, string firstName)
        {
            var subject = "Welcome to Fundoo";

            var body = $@"
                <h2>Hello {firstName},</h2>
                <p>Welcome to <b>Fundoo</b>!</p>
                <p>Your account has been created successfully.</p>
                <p>Start creating notes and stay organized 🚀</p>
                <br/>
                <p>– Fundoo Team</p>";

            SendEmail(toEmail, subject, body, true);
        }

        public void SendResetPasswordEmail(string toEmail, string token)
        {
            var subject = "Reset your Fundoo password";

            var body = $@"
                <h3>Password Reset Token</h3>
                <p>Use the token below to reset your password:</p>
                <p><b>{token}</b></p>
                <p>This token is valid for 15 minutes.</p>";

            SendEmail(toEmail, subject, body, true);
        }
    }
}
