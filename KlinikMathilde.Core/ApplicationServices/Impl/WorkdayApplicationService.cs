using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class WorkdayApplicationService : IWorkdayApplicationService
    {
        private readonly IWorkdayRepository _workRep;
        private readonly IBookingRepository _bookingRep;
        private readonly IEmailService _emailService;
        private readonly ITimeHelper _timeHelper;

        public WorkdayApplicationService(ITimeHelper timeHelper, IWorkdayRepository workRep, IBookingRepository bookingRep, IEmailService emailService)
        {
            _workRep = workRep;
            _bookingRep = bookingRep;
            _emailService = emailService;
            _timeHelper = timeHelper;

        }
        public Workday AddWorkday(Workday toAdd)
        {
            var denmarkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            // Set the workdate date to danish time
            var danishTimeStarting = TimeZoneInfo.ConvertTimeFromUtc(toAdd.StartingHours, denmarkTimeZone);
            var danishTimeEnding = TimeZoneInfo.ConvertTimeFromUtc(toAdd.EndingHours, denmarkTimeZone);
            toAdd.StartingHours = danishTimeStarting;
            toAdd.EndingHours = danishTimeEnding;
            // Set the break dates to danish time
            if (toAdd.Breaks != null)
            {
                foreach (var workBreak in toAdd.Breaks)
                {
                    var breakStart = TimeZoneInfo.ConvertTimeFromUtc(workBreak.BreakStart, denmarkTimeZone);
                    var breakEnd = TimeZoneInfo.ConvertTimeFromUtc(workBreak.BreakEnd, denmarkTimeZone);
                    workBreak.BreakStart = breakStart;
                    workBreak.BreakEnd = breakEnd;
                }
            }

            if (toAdd.Breaks != null && toAdd.Breaks.Count > 2)
            {
                throw new InvalidDataException("Kun 2 pauser er tilladt");
            }

            var dayFromRep = _workRep.GetWorkdays()
                .FirstOrDefault(x => x.StartingHours.Date == toAdd.StartingHours.Date);
            if (dayFromRep != null)
            {
                throw new WorkdayAlreadyMadeException("En arbejdsdag er allerede indskrevet den pågældende dag");
            }

            // Check if the start and end time is on the same day
            if (toAdd.StartingHours.Date != toAdd.EndingHours.Date)
            {
                throw new InvalidDateException("Start og slut tiden skal være på samme dag");
            }
            // Check if the starting hours are before ending hours
            if (toAdd.StartingHours >= toAdd.EndingHours)
            {
                throw new InvalidDateException("Starttidspunktet skal være før sluttidspunktet");
            }
            if (toAdd.Breaks != null)
            {
                foreach (var workBreak in toAdd.Breaks)
                {
                    // Check that the start break and end break times are correct
                    if (workBreak.BreakStart >= workBreak.BreakEnd)
                    {
                        throw new InvalidBreakException("Starttidspunktet skal være før sluttidspunktet i en pause");
                    }
                    // Check that all breaks are within the start and end time
                    bool breakStartIsValid = false;
                    bool breakEndIsValid = false;
                    if (workBreak.BreakStart >= toAdd.StartingHours && workBreak.BreakStart < toAdd.EndingHours)
                    {
                        breakStartIsValid = true;
                    }
                    if (workBreak.BreakEnd > toAdd.StartingHours && workBreak.BreakEnd <= toAdd.EndingHours)
                    {
                        breakEndIsValid = true;
                    }
                    if (breakEndIsValid && breakStartIsValid)
                    {
                        // Is a valid break
                    }
                    else
                    {
                        throw new InvalidBreakException("Pauser skal være indenfor start- og slut tidspunktet");
                    }
                }
                // Check if the breaks overlap
                if (toAdd.Breaks.Count == 2)
                {
                    var break1 = toAdd.Breaks[0];
                    var break2 = toAdd.Breaks[1];
                    if (break1.BreakStart >= break2.BreakStart && break1.BreakStart <= break2.BreakEnd)
                    {
                        throw new BreaksOverlapException("Pauserne overlapper hinanden");
                    }
                    if (break1.BreakEnd >= break2.BreakStart && break1.BreakEnd <= break2.BreakEnd)
                    {
                        throw new BreaksOverlapException("Pauserne overlapper hinanden");
                    }
                }
            }
            return _workRep.AddWorkday(toAdd);
        }

        public List<Workday> AddWorkdayRange(List<Workday> toAdd)
        {
            foreach (var workday in toAdd)
            {
                AddWorkday(workday);
            }
            return toAdd;
        }

        public Workday DeleteWorkday(int id)
        {
            var workday = _workRep.GetWorkdayById(id);
            if (workday == null)
            {
                throw new InvalidIdException("Ingen arbejdsdag med det givne ID");
            }

            if (workday.StartingHours.Date < _timeHelper.GetCurrentTimeInDanishTime().Date)
            {
                throw new InvalidDateException("Du kan ikke slette en arbejdsdag i fortiden");
            }

            var bookingList = _bookingRep.GetBookings().Where(x => x.StartTime.Date == workday.StartingHours.Date).ToList();
            if (bookingList.Count > 0)
            {
                _emailService.SendCancelationEmail(bookingList);
                _bookingRep.DeleteBookings(bookingList);
            }
            return _workRep.DeleteWorkday(id);
        }
    }
}
