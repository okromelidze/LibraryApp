using Library.Application.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public  void SendEmail(string to, string subject, string body)
        {
            string? pass = _configuration["smtpPassword"];

            if (string.IsNullOrWhiteSpace(pass))
            {
                throw new Exception("SMTP password is missing!");
            }
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
            client.UseDefaultCredentials = false;
            client.Credentials = new NetworkCredential("bla349141@gmail.com", pass);
            client.EnableSsl = true;



            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress("bla349141@gmail.com");
            mailMessage.To.Add(to);
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;

            client.Send(mailMessage);

        }
    }
}
