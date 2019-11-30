using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class EmailApplicationService : IEmailApplicationService
    {
        private SmtpClient _smtpServer;
        private String _email;

        private void SetupMailService()
        {
            // Load email settings from txt file
            string[] lines = System.IO.File.ReadAllLines(@"EmailSettings.txt");
            _email = lines[0].Substring(6);
            String _pass = lines[1].Substring(5);
            // Setup SmtpClient
            _smtpServer = new SmtpClient(lines[3].Substring(7));
            _smtpServer.Port = int.Parse(lines[2].Substring(5));
            _smtpServer.Credentials = new System.Net.NetworkCredential(_email, _pass);
            _smtpServer.EnableSsl = true;

        }

        public void SendBookingConfirmation(User chosenUser, Booking booking)
        {
            SetupMailService();

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(chosenUser.Email);
            mail.Subject = "Booking confirmed";
            mail.Body = "Your booking has been placed. I am looking forward to your visit";
            _smtpServer.Send(mail);
        }

        public void SendActivationEmail(User chosenUser, string token)
        {
            SetupMailService();
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(chosenUser.Email);
            mail.Subject = "Activation";
            mail.Body = "You need to press this link to activate your account: http://localhost:4200/login/activateuser/" + token;
            _smtpServer.Send(mail);
        }

        public void SendPasswordReset(string email, string token)
        {
            SetupMailService();
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(email);
            mail.Subject = "Password reset";
            mail.Body = "You need to press this link to reset your password: http://localhost:4200/login/resetpassword/" + token;
            _smtpServer.Send(mail);
        }

        public void SendMessageFromVisitor(MessageModel message)
        {
            SetupMailService();
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(_email);
            if (message.Email == null || message.Email == "")
            {
                mail.Subject = "Message from " + message.Name;
            }
            else
            {
                mail.Subject = "Message from " + message.Name + " with the e-mail: " + message.Email;
            }
            mail.Body = message.Message;
            _smtpServer.Send(mail);
        }
    }
}


