using Microsoft.VisualStudio.TestTools.UnitTesting;
using KlinikMathilde.Core.ApplicationServices.Impl;
using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.DomainServices;
using Moq;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using System.IO;

namespace KlinikMathilde.Core.ApplicationServices.Impl.Tests
{
    [TestClass()]
    public class WorkdayApplicationServiceTests
    {

        [TestMethod()]
        public void AddWorkdayIsAlreadyMadeException()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday { StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
            EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
           };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday { StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<WorkdayAlreadyMadeException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void AddWorkdayStartAndEndMustBeOnSameDayException()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday
            {
                StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday
            {
                StartingHours = new DateTime(2017, 12, 3, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 4, 15, 0, 0),
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<InvalidDateException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void StartTimeMustBeBeforeEndTimeException()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday
            {
                StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday
            {
                StartingHours = new DateTime(2017, 12, 3, 13, 0, 0),
                EndingHours = new DateTime(2017, 12, 3, 11, 0, 0),
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<InvalidDateException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void BreakMustBeWithinStartAndEndException()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday
            {
                StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday
            {
                StartingHours = new DateTime(2017, 12, 4, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 4, 15, 0, 0),
                Breaks = new List<WorkBreak> { new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 14, 0, 0),
                BreakEnd = new DateTime(2017, 12, 4, 16, 0, 0)} }
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<InvalidBreakException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void AllBreaksMustBeWithinStartAndEndException()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday
            {
                StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday
            {
                StartingHours = new DateTime(2017, 12, 4, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 4, 15, 0, 0),
                Breaks = new List<WorkBreak> { new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 14, 0, 0),
                BreakEnd = new DateTime(2017, 12, 4, 14, 15, 0)}, new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 14, 45, 0),
                BreakEnd = new DateTime(2017, 12, 4, 16, 15, 0)} }
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<InvalidBreakException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void BreaksMustNotOverlapException()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday
            {
                StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday
            {
                StartingHours = new DateTime(2017, 12, 4, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 4, 15, 0, 0),
                Breaks = new List<WorkBreak> { new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 14, 0, 0),
                BreakEnd = new DateTime(2017, 12, 4, 14, 15, 0)}, new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 14, 7, 0),
                BreakEnd = new DateTime(2017, 12, 4, 14, 17, 0)} }
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<BreaksOverlapException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void BreaksMustNotOverlapException2()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday
            {
                StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday
            {
                StartingHours = new DateTime(2017, 12, 4, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 4, 15, 0, 0),
                Breaks = new List<WorkBreak> { new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 11, 0, 0),
                BreakEnd = new DateTime(2017, 12, 4, 12, 15, 0)}, new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 10, 7, 0),
                BreakEnd = new DateTime(2017, 12, 4, 11, 17, 0)} }
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<BreaksOverlapException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void BreakStartTimeMustBeBeforeEndException()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday
            {
                StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday
            {
                StartingHours = new DateTime(2017, 12, 4, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 4, 15, 0, 0),
                Breaks = new List<WorkBreak> { new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 16, 0, 0),
                BreakEnd = new DateTime(2017, 12, 4, 14, 0, 0)} }
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<InvalidBreakException>(() => workService.AddWorkday(newWorkDay));
        }
        [TestMethod()]
        public void NoMoreThanTwoBreaksAllowedException()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var workRep = new Mock<IWorkdayRepository>();
            // Bookings
            var booking1 = new Booking { Id = 1, StartTime = new DateTime() };
            var booking2 = new Booking { Id = 2, StartTime = new DateTime() };
            var booking3 = new Booking { Id = 3, StartTime = new DateTime() };
            var list = new List<Booking> { booking1, booking2, booking3 };

            bookingRep.Setup(x => x.GetBookings()).Returns(list);

            // Workdays
            var workday = new Workday
            {
                StartingHours = new DateTime(2017, 12, 2, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 2, 15, 0, 0),
            };
            var wList = new List<Workday> { workday };
            workRep.Setup(x => x.GetWorkdays()).Returns(wList);


            // New work day
            var newWorkDay = new Workday
            {
                StartingHours = new DateTime(2017, 12, 4, 8, 0, 0),
                EndingHours = new DateTime(2017, 12, 4, 15, 0, 0),
                Breaks = new List<WorkBreak> { new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 16, 0, 0),
                BreakEnd = new DateTime(2017, 12, 4, 14, 0, 0)}, new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 16, 0, 0),
                BreakEnd = new DateTime(2017, 12, 4, 14, 0, 0)}, new WorkBreak { BreakStart = new DateTime(2017, 12, 4, 16, 0, 0),
                BreakEnd = new DateTime(2017, 12, 4, 14, 0, 0)} }
            };
            WorkdayApplicationService workService = new WorkdayApplicationService(bookingRep.Object, workRep.Object);
            Assert.ThrowsException<InvalidDataException>(() => workService.AddWorkday(newWorkDay));
        }
    }
}