using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;

namespace Business_Logic_Layer
{
    public interface IEmailService
    {
        void SendWelcomeEmail(string toEmail, string firstName);
        void SendResetPasswordEmail(string toEmail, string token);
    }
}
