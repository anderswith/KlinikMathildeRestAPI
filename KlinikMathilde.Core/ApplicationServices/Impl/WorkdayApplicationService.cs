using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class WorkdayApplicationService : IWorkdayApplicationService
    {
        private IBookingRepository _bookingRep;
        private IWorkdayRepository _workRep;

        public WorkdayApplicationService(IBookingRepository bookRep, IWorkdayRepository workRep)
        {
            _bookingRep = bookRep;
            _workRep = workRep;
        }
        public Workday AddWorkday(Workday toAdd)
        {
            var denmarkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            // Set the booking date to danish time
            var danishTimeStarting = TimeZoneInfo.ConvertTimeFromUtc(toAdd.StartingHours, denmarkTimeZone);
            var danishTimeEnding = TimeZoneInfo.ConvertTimeFromUtc(toAdd.EndingHours, denmarkTimeZone);
            toAdd.StartingHours = danishTimeStarting;
            toAdd.EndingHours = danishTimeEnding;
            // Set the break dates to danish time
            if(toAdd.Breaks != null)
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
                throw new InvalidDataException("Only 2 breaks allowed");
            }

            var dayFromRep = _workRep.GetWorkdays().Where
                (x => x.StartingHours.Date == toAdd.StartingHours.Date).FirstOrDefault();
            if (dayFromRep != null)
            {
                throw new WorkdayAlreadyMadeException("A workday already exists with the given date");
            }

            // Check if the start and end time is on the same day
            if (toAdd.StartingHours.Date != toAdd.EndingHours.Date)
            {
                throw new InvalidDateException("The starting and ending time must be on the same date");
            }
            // Check if the starting hours are before ending hours
            if (toAdd.StartingHours >= toAdd.EndingHours)
            {
                throw new InvalidDateException("The starting hours has to be before the ending hours");
            }
            if(toAdd.Breaks != null) {
                foreach (var workBreak in toAdd.Breaks)
                {
                    // Check that the start break and end break times are correct

                    if (workBreak.BreakStart >= workBreak.BreakEnd)
                    {
                        throw new InvalidBreakException("The starting hours has to be before the ending hours in a break");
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
                        throw new InvalidBreakException("The breaks must be within start and end time");
                    }
                    
                }
                // Check if the breaks overlap
                if (toAdd.Breaks.Count == 2)
                {
                    var break1 = toAdd.Breaks[0];
                    var break2 = toAdd.Breaks[1];
                    if(break1.BreakStart >= break2.BreakStart && break1.BreakStart<=break2.BreakEnd)
                    {
                        throw new BreaksOverlapException("The breaks overlap");
                    }
                    if(break1.BreakEnd >= break2.BreakStart && break1.BreakEnd <= break2.BreakEnd)
                    {
                        throw new BreaksOverlapException("The breaks overlap");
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
            throw new NotImplementedException();
        }

        public Workday UpdateWorkday(Workday toUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
