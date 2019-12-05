using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class BookingApplicationService: IBookingApplicationService
    {
        private IBookingRepository _rep;
        private ITreatmentRepository _treatmentRep;
        private IAuthenticationHelper _authHelper;

        public BookingApplicationService(IBookingRepository rep, ITreatmentRepository treatmentRep, IAuthenticationHelper auth)
        {
            _rep = rep;
            _treatmentRep = treatmentRep;
            _authHelper = auth;
        }

        public Booking AddBooking(Booking booking, string token)
        {
            // Set the booking date to danish time
            var denmarkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            var danishTime = TimeZoneInfo.ConvertTimeFromUtc(booking.BookingDate, denmarkTimeZone);
            booking.BookingDate = danishTime;

            if (booking.User == null)
            {
                throw new NoUserException("A booking must have a user");
            }
            // Makes sure the user Id in the booking and the Id in the token is the same - for security
            _authHelper.ValidateToken(TokenOption.Login, token, out ValidateTokenResult result);
            if (result.Id != booking.User.Id)
            {
                throw new InvalidIdException("ID mismatch");
            }

            if (booking.BookingLines == null)
            {
                throw new InvalidOperationException("A booking must have at least one service");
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

            if (booking.StartTime < DateTime.Now)
            {
                throw new InvalidDateException("A booking can't be in the past");
            }
            // Check if the booking time is on a work day
            var workDay = _rep.GetWorkDays().FirstOrDefault(x => x.StartingHours.Date == booking.StartTime.Date);
            if (workDay == null)
            {
                throw new InvalidDateException("The requested booking date isn't on an available work day");
            }
            // Check if the booking extends the working day

            if (booking.StartTime < workDay.StartingHours)
            {
                throw new ExtendingWorkdayException("The booking starts before the working day begins");
            }
            if (workDay.EndingHours < booking.StartTime.AddMinutes(booking.Duration))
            {
                throw new ExtendingWorkdayException("The booking ends after the working day ends");
            }
            // Check if the booking interferes with the break(s)
            if (workDay.Breaks != null)
            {
                foreach (var currentBreak in workDay.Breaks)
                {
                    if (currentBreak.BreakStart < booking.StartTime && currentBreak.BreakEnd > booking.StartTime)
                    {
                        throw new BookingIsInBreakException("The booking can't start during the break");
                    }
                    DateTime bookingEnd = booking.StartTime.AddMinutes(booking.Duration);
                    if (currentBreak.BreakEnd > bookingEnd && currentBreak.BreakStart < bookingEnd)
                    {
                        throw new BookingIsInBreakException("The booking can't end during the break");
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
                    throw new InvalidDateException("The requested booking is overlapping with another");
                }
                if (preBook.StartTime < bookEndTime && bookEndTime <= preBookEndTime)
                {
                    throw new InvalidDateException("The requested booking is overlapping with another");
                }
            }
            return _rep.AddBooking(booking);
        }

        private int CalculateTotalDuration(List<BookingLine> allBookingLines)
        {
            int total = 0;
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


        public Booking DeleteBooking(int bookingId, string token)
        {
            var now = DateTime.Now.ToUniversalTime();
            var denmarkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            var danishTimeNow = TimeZoneInfo.ConvertTimeFromUtc(now, denmarkTimeZone);
            

            var booking =_rep.GetBookingById(bookingId);
            if(booking == null)
            {
                throw new InvalidIdException("No booking with given id");
            }

            if (booking.StartTime < danishTimeNow.AddHours(24))
            {
                throw new InvalidDateException("Can't cancel a booking this late!");
            }

            // Uses the validateToken method to get the ID 
            _authHelper.ValidateToken(TokenOption.Login, token, out ValidateTokenResult result);

            if (result.Id != booking.User.Id)
            {
                throw new InvalidIdException("Mismatch between ID's");
            }

            return _rep.DeleteBooking(booking);
        }

        public Booking GetBookingById(int id)
        {
            throw new NotImplementedException();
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
        public List<DateTime> GetAvailableBookingTimes(int duration, DateTime chosenDate)
        {
            List<DateTime> availableBookingTimes = new List<DateTime>();

            var workingDay = _rep.GetWorkDays().FirstOrDefault(x => x.StartingHours.Date == chosenDate.Date);
            if (workingDay == null)
            {
                // Not even a working day
                return availableBookingTimes;
            }
            // Check each 15 minutes of the day if there is space for the booking

            // Get all bookings on the same day as the chosen date
            var allBookings = _rep.GetBookings().Where(x => x.StartTime.Date == chosenDate.Date && x.User != null).ToList();

            // Check if the current time interferes with another booking 
            bool reachedEnd = false;
            DateTime tempStart = workingDay.StartingHours;
            DateTime tempEnd = tempStart.AddMinutes(duration);
            while (!reachedEnd)
            {
                bool validBookingTime = true;
                // Check if the current time overlaps any bookings
                foreach (var preBook in allBookings)
                {
                    DateTime preBookEndTime = preBook.StartTime.AddMinutes(preBook.Duration);
                    if (preBook.StartTime <= tempStart && preBookEndTime > tempStart  )
                    {
                        validBookingTime = false; ;
                    }
                    if (preBookEndTime >=tempEnd && preBook.StartTime < tempEnd)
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

                        if(tempStart<currentBreak.BreakStart && tempEnd > currentBreak.BreakEnd)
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
            foreach (var item in availableBookingTimes)
            {
                System.Diagnostics.Debug.WriteLine(item);
            }
            return availableBookingTimes;
        }

        public List<Workday> GetAvailableDays(DateTime now)
        {
            return _rep.GetWorkDays().OrderBy(x => x.StartingHours).Where(x => x.StartingHours.Date >= now.Date).ToList();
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

