using System;
using System.Collections.Generic;
using System.IO;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace KlinikMathilde.CoreTests.ApplicationServices.Impl
{
    [TestClass()]
    public class WorkdayApplicationServiceTests
    {

        [TestMethod()]
        public void AddWorkdayIsAlreadyMadeException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();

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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<WorkdayAlreadyMadeException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void AddWorkdayStartAndEndMustBeOnSameDayException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();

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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<InvalidDateException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void StartTimeMustBeBeforeEndTimeException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();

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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<InvalidDateException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void BreakMustBeWithinStartAndEndException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();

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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<InvalidBreakException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void AllBreaksMustBeWithinStartAndEndException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<InvalidBreakException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void BreaksMustNotOverlapException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<BreaksOverlapException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void BreaksMustNotOverlapException2()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();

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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<BreaksOverlapException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod()]
        public void BreakStartTimeMustBeBeforeEndException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<InvalidBreakException>(() => workService.AddWorkday(newWorkDay));
        }
        [TestMethod()]
        public void NoMoreThanTwoBreaksAllowedException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();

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
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<InvalidDataException>(() => workService.AddWorkday(newWorkDay));
        }

        [TestMethod]
        public void DeleteWorkdayWithInvalidIdThrowsException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            Workday workDay = null;
            workRep.Setup(x => x.GetWorkdayById(It.IsAny<int>())).Returns(workDay);
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<InvalidIdException>(() => workService.DeleteWorkday(9));
        }

        [TestMethod]
        public void DeleteWorkdayInThePastThrowsException()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            Workday workDay = new Workday { StartingHours = DateTime.Now.AddDays(-3) };
            workRep.Setup(x => x.GetWorkdayById(It.IsAny<int>())).Returns(workDay);
            timeHelper.Setup(x => x.GetCurrentTimeInDanishTime()).Returns(DateTime.Now);
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            Assert.ThrowsException<InvalidDateException>(() => workService.DeleteWorkday(9));
        }

        [TestMethod]
        public void RepositoryIsCalledOnceWithCorrectInput()
        {
            var workRep = new Mock<IWorkdayRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            Workday workDay = new Workday();
            workRep.Setup(x => x.GetWorkdayById(It.IsAny<int>())).Returns(workDay);
            var list = new List<Booking>();
            bookingRep.Setup(x => x.GetBookings()).Returns(list);
            WorkdayApplicationService workService = new WorkdayApplicationService(timeHelper.Object, workRep.Object, bookingRep.Object, emailService.Object);
            workService.DeleteWorkday(9);
            workRep.Verify(x => x.DeleteWorkday(It.IsAny<int>()), Times.Once());
        }
    }
}