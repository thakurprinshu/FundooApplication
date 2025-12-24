using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public void SendWelcomeEmail(string toEmail, string firstName)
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
                Subject = "Welcome to Fundoo 🎉",
                Body = $@"
                    <h2>Hello {firstName},</h2>
                    <p>Welcome to <b>Fundoo</b>!</p>
                    <p>Your account has been created successfully.</p>
                    <p>Start creating notes and stay organized 🚀</p>
                    <br/>
                    <p>– Fundoo Team</p>",
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);
            smtp.Send(mail);
        }
    }
}

