using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace CanticleWEB.Application.Common
{
    public class EmailHelper
    {
        private readonly IConfiguration _configuration;

        public EmailHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendOtpAsync(string toEmail, string otp)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string senderEmail = _configuration["Email_Credential:SenderEmail"];
                string senderPass = _configuration["Email_Credential:SenderPass"];

                using var mail = new MailMessage
                {
                    From = new MailAddress(senderEmail),
                    Subject = "Password Reset OTP",
                    Body = $"Your OTP is {otp}. Valid for 10 minutes.",
                    IsBodyHtml = false
                };

                mail.To.Add(toEmail);

                using var smtp = new SmtpClient("smtppro.zoho.in", 587)
                {
                    EnableSsl = true,             
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(
                         senderEmail,
                         senderPass 
                     )
                };

                await smtp.SendMailAsync(mail);
            }
            catch (SmtpException ex)
            {
                throw new Exception($"SMTP error while sending OTP: {ex.Message}", ex);
            }

        }

    }
}
