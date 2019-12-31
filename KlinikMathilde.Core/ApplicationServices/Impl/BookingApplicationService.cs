using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class BookingApplicationService : IBookingApplicationService
    {
        private readonly IBookingRepository _rep;
        private readonly ITreatmentRepository _treatmentRep;
        private readonly ITimeHelper _timeHelper;
        private readonly IEmailService _emailService;

        public BookingApplicationService(IBookingRepository rep, ITreatmentRepository treatmentRep, ITimeHelper timeHelper, IEmailService emailService)
        {
            _rep = rep;
            _treatmentRep = treatmentRep;
            _timeHelper = timeHelper;
            _emailService = emailService;
        }

        public Booking AddBooking(Booking booking)
        {
            // Set the booking date to danish time
            var denmarkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            var danishTime = TimeZoneInfo.ConvertTimeFromUtc(booking.BookingDate, denmarkTimeZone);
            booking.BookingDate = danishTime;

            if (booking.User == null)
            {
                throw new NoUserException("En booking skal have en bruger");
            }


            if (booking.BookingLines == null)
            {
                throw new InvalidOperationException("En booking skal have mindst 1 behandling");
            }

            // Get correct information on each treatment
            foreach (var bookLine in booking.BookingLines)
            {
                var treatment = _treatmentRep.GetTreatmentById(bookLine.TreatmentId);
                bookLine.Treatment = treatment;
                bookLine.Price = treatment.Price;

            }
            // Set total duration
            booking.Duration = CalculateTotalDuration(booking.BookingLines);
            // Set total price
            booking.TotalPrice = CalculateTotalPrice(booking.BookingLines);

            if (booking.StartTime < _timeHelper.GetCurrentTimeInDanishTime())
            {
                throw new InvalidDateException("En booking kan ikke ske i fortiden");
            }
            // Check if the booking time is on a work day
            var workDay = _rep.GetWorkDays().FirstOrDefault(x => x.StartingHours.Date == booking.StartTime.Date);
            if (workDay == null)
            {
                throw new InvalidDateException("Bookingen ligger ikke på en arbejdsdag");
            }
            // Check if the booking extends the working day

            if (booking.StartTime < workDay.StartingHours)
            {
                throw new ExtendingWorkdayException("Bookingen starter før arbejdsdagen begynder");
            }
            if (workDay.EndingHours < booking.StartTime.AddMinutes(booking.Duration))
            {
                throw new ExtendingWorkdayException("Bookingen slutter efter arbejdsdagen er slut");
            }
            // Check if the booking interferes with the break(s)
            if (workDay.Breaks != null)
            {
                foreach (var currentBreak in workDay.Breaks)
                {
                    if (currentBreak.BreakStart < booking.StartTime && currentBreak.BreakEnd > booking.StartTime)
                    {
                        throw new BookingIsInBreakException("En booking kan ikke starte i en pause");
                    }
                    DateTime bookingEnd = booking.StartTime.AddMinutes(booking.Duration);
                    if (currentBreak.BreakEnd > bookingEnd && currentBreak.BreakStart < bookingEnd)
                    {
                        throw new BookingIsInBreakException("En booking kan ikke slutte i en pause");
                    }
                }
            }


            // Check if it is possible to make the booking
            // Get all bookings on the same day as the requested booking
            var allBookings = _rep.GetBookings().Where(x => x.StartTime.Date == booking.StartTime.Date && x.User != null).ToList();
            // Check if the added bookings interferes with another booking 
            foreach (var preBook in allBookings)
            {
                DateTime preBookEndTime = preBook.StartTime.AddMinutes(preBook.Duration);
                DateTime bookEndTime = booking.StartTime.AddMinutes(booking.Duration);

                if (preBook.StartTime <= booking.StartTime && booking.StartTime < preBookEndTime)
                {
                    throw new InvalidDateException("Bookingen overlapper en anden");
                }
                if (preBook.StartTime < bookEndTime && bookEndTime <= preBookEndTime)
                {
                    throw new InvalidDateException("Bookingen overlapper en anden");
                }
            }
            var savedBooking = _rep.AddBooking(booking);
            _emailService.SendBookingConfirmation(booking.User, booking);
            return savedBooking;
        }

        private int CalculateTotalDuration(List<BookingLine> allBookingLines)
        {
            var total = 0;
            foreach (var booking in allBookingLines)
            {
                total += booking.Treatment.Duration;
            }
            return total;
        }

        private double CalculateTotalPrice(List<BookingLine> allBookingLines)
        {
            double total = 0;
            foreach (var booking in allBookingLines)
            {
                total += booking.Treatment.Price;
            }
            return total;
        }


        public Booking DeleteBooking(int bookingId, int userId)
        {

            var booking = _rep.GetBookingById(bookingId);
            if (booking == null)
            {
                throw new InvalidIdException("Ingen booking med det pågældende id");
            }

            if (userId != booking.User.Id)
            {
                throw new InvalidIdException("Uoverensstemmelse på id'erne");
            }

            if (booking.StartTime < _timeHelper.GetCurrentTimeInDanishTime().AddHours(24))
            {
                throw new InvalidDateException("En booking kan ikke annulleres så sent");
            }

            return _rep.DeleteBooking(booking);
        }

        public List<Booking> GetBookings()
        {
            var list = _rep.GetBookings().ToList();
            RemoveSensitiveData(list);
            return list;

        }

        public void RemoveSensitiveData(List<Booking> bookings)
        {
            foreach (var booking in bookings)
            {
                if (booking.User != null)
                {
                    booking.User.PasswordHash = null;
                    booking.User.PasswordSalt = null;
                }

                // Remove all sensitive information
                foreach (var bookingLine in booking.BookingLines)
                {
                    // Remove the nested user object
                    bookingLine.Treatment.BookingLines = null;
                }
            }
        }
        /**
         * Gets all available booking times with a spacing of 15 minutes
         */
        public List<DateTime> GetAvailableBookingTimes(int duration, DateTime inputDate)
        {
            var denmarkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            var danishTime = TimeZoneInfo.ConvertTimeFromUtc(inputDate.ToUniversalTime(), denmarkTimeZone);

            var availableBookingTimes = new List<DateTime>();

            var workingDay = _rep.GetWorkDays().FirstOrDefault(x => x.StartingHours.Date == danishTime.Date);
            if (workingDay == null)
            {
                // Not even a working day
                return availableBookingTimes;
            }
            // Check each 15 minutes of the day if there is space for the booking

            // Get all bookings on the same day as the chosen date
            var allBookings = _rep.GetBookings().Where(x => x.StartTime.Date == danishTime.Date && x.User != null).ToList();

            // Check if the current time interferes with another booking 
            bool reachedEnd = false;

            DateTime tempStart = workingDay.StartingHours;
            var currentTime = _timeHelper.GetCurrentTimeInDanishTime();
            if (workingDay.StartingHours.Date == currentTime.Date)
            {
                TimeSpan ts = new TimeSpan(currentTime.Hour + 1, 0, 0);
                tempStart = workingDay.StartingHours.Date + ts;
            }
            DateTime tempEnd = tempStart.AddMinutes(duration);
            while (!reachedEnd)
            {
                bool validBookingTime = true;
                // Check if the current time overlaps any bookings
                foreach (var preBook in allBookings)
                {
                    DateTime preBookEndTime = preBook.StartTime.AddMinutes(preBook.Duration);
                    if (preBook.StartTime <= tempStart && preBookEndTime > tempStart)
                    {
                        validBookingTime = false; ;
                    }
                    if (preBookEndTime >= tempEnd && preBook.StartTime < tempEnd)
                    {
                        validBookingTime = false; ;
                    }
                    if (tempStart < preBook.StartTime && tempEnd > preBookEndTime)
                    {
                        validBookingTime = false;
                    }
                }
                // Check if the booking is in a break
                // Check if the booking interferes with the break(s)
                if (workingDay.Breaks != null)
                {
                    foreach (var currentBreak in workingDay.Breaks)
                    {
                        if (currentBreak.BreakStart <= tempStart && currentBreak.BreakEnd > tempStart)
                        {
                            validBookingTime = false; ;
                        }
                        if (currentBreak.BreakEnd >= tempEnd && currentBreak.BreakStart < tempEnd)
                        {
                            validBookingTime = false; ;
                        }

                        if (tempStart < currentBreak.BreakStart && tempEnd > currentBreak.BreakEnd)
                        {
                            validBookingTime = false;
                        }
                    }
                }

                // Checks if the current time extends the end of the working day
                if (tempEnd > workingDay.EndingHours)
                {
                    reachedEnd = true;
                    break;
                }
                if (validBookingTime)
                {
                    availableBookingTimes.Add(tempStart);
                }
                tempStart = tempStart.AddMinutes(15);
                tempEnd = tempEnd.AddMinutes(15);
            }
            return availableBookingTimes;
        }

        public List<Workday> GetAvailableDays()
        {
            return _rep.GetWorkDays().OrderBy(x => x.StartingHours).Where(x => x.StartingHours.Date >= _timeHelper.GetCurrentTimeInDanishTime().Date).ToList();
        }

        public Booking DeleteBookingAsAdmin(int bookingId)
        {
            var booking = _rep.GetBookingById(bookingId);
            if (booking == null)
            {
                throw new InvalidIdException("No booking with given id");
            }
            return _rep.DeleteBooking(booking);
        }
    }
}

