using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KlinikMathilde.Infrastructure.Data.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ClinicContext _context;

        public BookingRepository(ClinicContext con)
        {
            _context = con;
        }
        public Booking AddBooking(Booking booking)
        {
            // Detach tracked entries
            var entries = _context.ChangeTracker.Entries().ToList();
            foreach (var entry in entries)
            {
                entry.State = EntityState.Detached;
            }
            _context.Bookings.Attach(booking);
            _context.Entry(booking).State = EntityState.Added;
            _context.SaveChanges();
            return booking;
        }

        public Booking DeleteBooking(Booking booking)
        {
            _context.Bookings.Attach(booking);
            _context.Entry(booking).State = EntityState.Deleted;
            _context.SaveChanges();
            return booking;
        }

        public IEnumerable<Workday> GetWorkDays()
        {
            return _context.Workdays.Include(x => x.Breaks).ToList();
        }

        public Booking GetBookingById(int id)
        {
            return _context.Bookings.Include(x => x.User).FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<Booking> GetBookings()
        {
            return _context.Bookings.Include(u => u.User).Include(p => p.BookingLines).ThenInclude(t => t.Treatment);
        }

        public List<Booking> DeleteBookings(List<Booking> bookings)
        {
            foreach (var booking in bookings)
            {
                _context.Bookings.Attach(booking);
                _context.Entry(booking).State = EntityState.Deleted;
            }
            _context.SaveChanges();
            return bookings;
        }
    }
}
