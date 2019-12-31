using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices
{
    public interface IBookingRepository
    {
        Booking AddBooking(Booking booking);
        Booking DeleteBooking(Booking booking);
        IEnumerable<Booking> GetBookings();
        Booking GetBookingById(int id);
        IEnumerable<Workday> GetWorkDays();

        List<Booking> DeleteBookings(List<Booking> bookings);
    }
}
