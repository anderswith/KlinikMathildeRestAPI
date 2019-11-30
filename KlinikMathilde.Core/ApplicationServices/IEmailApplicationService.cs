using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public interface IEmailApplicationService
    {
        void SendActivationEmail(User chosenUser, string token);
        void SendBookingConfirmation(User chosenUser, Booking booking);
        void SendPasswordReset(string email, string token);

        void SendMessageFromVisitor(MessageModel message);
    }
}
