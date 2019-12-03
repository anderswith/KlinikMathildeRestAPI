using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public interface IBookingApplicationService
    {
        Booking AddBooking(Booking booking, string token);
        Booking DeleteBooking(int bookingId, string token);
        Booking DeleteBookingAsAdmin(int bookingId);
        List<Booking> GetBookings();
        Booking GetBookingById(int id);
        List<DateTime> GetAvailableBookingTimes(int duration, DateTime chosenDay);
        List<Workday> GetAvailableDays(DateTime now);


    }
}
