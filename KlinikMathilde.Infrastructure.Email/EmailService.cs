using System.Collections.Generic;
using System.Net.Mail;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Infrastructure.Email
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
            mail.Subject = "Booking bekræftet";
            mail.Body = "Din booking er registreret. Jeg glæder mig til at se dig den følgende dato og tidspunkt: "
                + booking.StartTime.Day + "/" + booking.StartTime.Month + "-" + booking.StartTime.Year + " kl. " + booking.StartTime.TimeOfDay;
            _smtpServer.Send(mail);
        }

        public void SendActivationEmail(User chosenUser, string token)
        {
            SetupMailService();
            var mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(chosenUser.Email);
            mail.Subject = "Aktivering af profil";
            mail.Body = "Tryk på dette link for at aktivere din profil: https://klinikmathilde-1fcc6.firebaseapp.com/login/activateuser/" + token;
            _smtpServer.Send(mail);
        }

        public void SendPasswordReset(string email, string token)
        {
            SetupMailService();
            var mail = new MailMessage();
            mail.From = new MailAddress(_email);
            mail.To.Add(email);
            mail.Subject = "Nulstille adgangskode";
            mail.Body = "Tryk på dette link for at nulstille din adgangskode: https://klinikmathilde-1fcc6.firebaseapp.com/login/resetpassword/" + token;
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
                mail.Subject = "Besked fra " + message.Name;
            }
            else
            {
                mail.Subject = "Besked fra " + message.Name + " med følgende e-mail: " + message.Email;
            }
            mail.Body = message.Message;
            _smtpServer.Send(mail);
        }

        public void SendCancelationEmail(List<Booking> bookings)
        {
            SetupMailService();
            foreach (var booking in bookings)
            {
                var mail = new MailMessage();
                mail.From = new MailAddress(_email);
                mail.To.Add(booking.User.Email);
                mail.Subject = "Annullering af booking ";
                mail.Body = "Din booking d. "  + booking.StartTime.Day + " / " + booking.StartTime.Month 
                    + " - " + booking.StartTime.Year + " kl. " + booking.StartTime.TimeOfDay + " er desværre blevet aflyst.";
                _smtpServer.Send(mail);
            }
        }
    }
}


