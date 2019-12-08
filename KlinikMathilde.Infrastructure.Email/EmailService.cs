using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using System;
using System.Net.Mail;

namespace KlinikMathilde.Infrastructure.Data.Repositories
{
    public class EmailService : IEmailService
    {
        private SmtpClient _smtpServer;
        private string _email;

        private void SetupMailService()
        {
            // Load email settings from txt file
            string[] lines = System.IO.File.ReadAllLines(@"EmailSettings.txt");
            _email = lines[0].Substring(6);
            var pass = lines[1].Substring(5);
            // Setup SmtpClient
            _smtpServer = new SmtpClient(lines[3].Substring(7));
            _smtpServer.Port = int.Parse(lines[2].Substring(5));
            _smtpServer.Credentials = new System.Net.NetworkCredential(_email, pass);
            _smtpServer.EnableSsl = true;

        }

        public void SendBookingConfirmation(User chosenUser, Booking booking)
        {
            SetupMailService();

            var mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(chosenUser.Email);
            mail.Subject = "Booking confirmed";
            mail.Body = "Your booking has been placed. I am looking forward to your visit the following date: " + booking.StartTime.Day + "/" + booking.StartTime.Month + "-" + booking.StartTime.Year + " at " + booking.StartTime.TimeOfDay;
            _smtpServer.Send(mail);
        }

        public void SendActivationEmail(User chosenUser, string token)
        {
            SetupMailService();
            var mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(chosenUser.Email);
            mail.Subject = "Activation";
            mail.Body = "You need to press this link to activate your account: http://localhost:4200/login/activateuser/" + token;
            _smtpServer.Send(mail);
        }

        public void SendPasswordReset(string email, string token)
        {
            SetupMailService();
            var mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(email);
            mail.Subject = "Password reset";
            mail.Body = "You need to press this link to reset your password: http://localhost:4200/login/resetpassword/" + token;
            _smtpServer.Send(mail);
        }

        public void SendMessageFromVisitor(MessageModel message)
        {
            SetupMailService();
            var mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(_email);
            if (string.IsNullOrEmpty(message.Email))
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


