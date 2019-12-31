using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices
{
    public interface IEmailService
    {
        void SendActivationEmail(User chosenUser, string token);
        void SendBookingConfirmation(User chosenUser, Booking booking);
        void SendPasswordReset(string email, string token);
        void SendMessageFromVisitor(MessageModel message);
        void SendCancelationEmail(List<Booking> bookings);
    }
}
