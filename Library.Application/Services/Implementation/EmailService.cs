using Library.Application.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class EmailService : IEmailService
    {
        public  void SendEmail(string to, string subject, string body)
        {
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
            client.UseDefaultCredentials = false;
            client.Credentials = new NetworkCredential("bla349141@gmail.com", "lyte ojfb hhis eavb");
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
