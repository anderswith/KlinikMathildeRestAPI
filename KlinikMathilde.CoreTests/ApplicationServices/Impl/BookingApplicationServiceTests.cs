using Microsoft.VisualStudio.TestTools.UnitTesting;
using KlinikMathilde.Core.ApplicationServices.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using Moq;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl.Tests
{
    [TestClass()]
    public class BookingApplicationServiceTests
    {

        [TestMethod()]
        public void BookingStartTimeCantBeInThePastTest()
        {
            var bookingRep = new Mock<IBookingRepository>();
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Id = 1, Name = "Massage", Price = 200, Duration = 15 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);
            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { BookingLines = list, StartTime = DateTime.Now.AddDays(-3), User = new User { Id = 1 } };

            Assert.ThrowsException<InvalidDateException>(() => bookService.AddBooking(booking, "token"));
        }

        [TestMethod()]
        public void BookingMustHaveBookinglinesTest()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Booking booking = new Booking { BookingLines = null, StartTime = DateTime.Now.AddDays(-3), User = new User { Id = 1 } };
            Assert.ThrowsException<InvalidOperationException>(() => bookService.AddBooking(booking, "token"));
        }
        [TestMethod()]
        public void BookingMustHaveStartTimeTest()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Id = 1, Name = "Massage", Price = 200, Duration = 15 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);

            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { BookingLines = list, User = new User { Id = 1 } };
            Assert.ThrowsException<InvalidDateException>(() => bookService.AddBooking(booking, "token"));
        }
        [TestMethod()]
        public void BookingMustHaveUserTest()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Name = "Massage", Price = 200, Duration = 15, Id = 1 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);
            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { BookingLines = list, StartTime = DateTime.Now.AddDays(3) };
            Assert.ThrowsException<NoUserException>(() => bookService.AddBooking(booking, "token"));
        }
        [TestMethod()]
        public void BookingMustBeOnAWorkingDayTest()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            Workday day = new Workday { StartingHours = new DateTime(2055, 10, 2, 8, 0, 0), EndingHours = new DateTime(2055, 10, 2, 16, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Name = "Massage", Price = 200, Duration = 15, Id = 1 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);
            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { User = new User { Id = 1 }, BookingLines = list, StartTime = new DateTime(2055, 10, 1, 8, 0, 0) };
            Assert.ThrowsException<InvalidDateException>(() => bookService.AddBooking(booking, "token"));
        }
        [TestMethod()]
        public void BookingMustNotEndAfterWorkingDay()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            Workday day = new Workday { StartingHours = new DateTime(2055, 10, 2, 8, 0, 0), EndingHours = new DateTime(2055, 10, 2, 16, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Name = "Massage", Price = 200, Duration = 45, Id = 1 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);
            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { User = new User { Id = 1 }, BookingLines = list, StartTime = new DateTime(2055, 10, 2, 15, 30, 0) };
            Assert.ThrowsException<ExtendingWorkdayException>(() => bookService.AddBooking(booking, "token"));
        }
        [TestMethod()]
        public void BookingMustNotStartBeforeWorkingDay()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            Workday day = new Workday { StartingHours = new DateTime(2055, 10, 2, 8, 0, 0), EndingHours = new DateTime(2055, 10, 2, 16, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Name = "Massage", Price = 200, Duration = 45, Id = 1 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);
            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { User = new User { Id = 1 }, BookingLines = list, StartTime = new DateTime(2055, 10, 2, 7, 30, 0) };
            Assert.ThrowsException<ExtendingWorkdayException>(() => bookService.AddBooking(booking, "token"));
        }
        [TestMethod()]
        public void BookingMustNotOverlapTest()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            Workday day = new Workday { StartingHours = new DateTime(2055, 10, 2, 8, 0, 0), EndingHours = new DateTime(2055, 10, 2, 16, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            //Make premade bookings
            Booking book1 = new Booking { Duration = 30, User = new User { Id = 1 }, StartTime = new DateTime(2055, 10, 2, 8, 0, 0) };
            Booking book2 = new Booking { Duration = 30, User = new User { Id = 2 }, StartTime = new DateTime(2055, 10, 2, 10, 0, 0) };
            bookingRep.Setup(x => x.GetBookings()).Returns(new List<Booking> { book1, book2 });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Name = "Massage", Price = 200, Duration = 15, Id = 1 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);
            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { User = new User { Id = 1 }, BookingLines = list, StartTime = new DateTime(2055, 10, 2, 10, 15, 0) };
            Assert.ThrowsException<InvalidDateException>(() => bookService.AddBooking(booking, "token"));
        }
        [TestMethod()]
        public void BookingMustNotEndInBreak()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            WorkBreak b1 = new WorkBreak { BreakStart = new DateTime(2055, 10, 2, 11, 30, 0), BreakEnd = new DateTime(2055, 10, 2, 12, 0, 0) };
            Workday day = new Workday { Breaks = new List<WorkBreak> { b1 }, StartingHours = new DateTime(2055, 10, 2, 8, 0, 0), EndingHours = new DateTime(2055, 10, 2, 16, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            //Make premade bookings
            Booking book1 = new Booking { Duration = 30, User = new User { Id = 1 }, StartTime = new DateTime(2055, 10, 2, 8, 0, 0) };
            Booking book2 = new Booking { Duration = 30, User = new User { Id = 2 }, StartTime = new DateTime(2055, 10, 2, 10, 0, 0) };
            bookingRep.Setup(x => x.GetBookings()).Returns(new List<Booking> { book1, book2 });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Name = "Massage", Price = 200, Duration = 30, Id = 1 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);
            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { User = new User { Id = 1 }, BookingLines = list, StartTime = new DateTime(2055, 10, 2, 11, 15, 0) };
            Assert.ThrowsException<BookingIsInBreakException>(() => bookService.AddBooking(booking, "token"));
        }
        [TestMethod()]
        public void BookingMustNotStartInBreak()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            WorkBreak b1 = new WorkBreak { BreakStart = new DateTime(2055, 10, 2, 11, 30, 0), BreakEnd = new DateTime(2055, 10, 2, 12, 0, 0) };
            Workday day = new Workday { Breaks = new List<WorkBreak> { b1 }, StartingHours = new DateTime(2055, 10, 2, 8, 0, 0), EndingHours = new DateTime(2055, 10, 2, 16, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            //Make premade bookings
            Booking book1 = new Booking { Duration = 30, User = new User { Id = 1 }, StartTime = new DateTime(2055, 10, 2, 8, 0, 0) };
            Booking book2 = new Booking { Duration = 30, User = new User { Id = 2 }, StartTime = new DateTime(2055, 10, 2, 10, 0, 0) };
            bookingRep.Setup(x => x.GetBookings()).Returns(new List<Booking> { book1, book2 });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Treatment chosenService = new Treatment { Name = "Massage", Price = 200, Duration = 30, Id = 1 };
            treatmentRep.Setup(x => x.GetTreatmentById(It.IsAny<int>())).Returns(chosenService);
            List<BookingLine> list = new List<BookingLine> { new BookingLine { Treatment = chosenService, TreatmentId = 1, Price = 200 } };
            Booking booking = new Booking { User = new User { Id = 1 }, BookingLines = list, StartTime = new DateTime(2055, 10, 2, 11, 35, 0) };
            Assert.ThrowsException<BookingIsInBreakException>(() => bookService.AddBooking(booking, "token"));
        }

        [TestMethod()]
        public void GetAvailableBookingsTest()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            Workday day = new Workday { StartingHours = new DateTime(2055, 10, 2, 8, 0, 0), EndingHours = new DateTime(2055, 10, 2, 12, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            //Make premade bookings
            Booking book1 = new Booking { Duration = 30, User = new User { Id = 1 }, StartTime = new DateTime(2055, 10, 2, 8, 0, 0) };
            Booking book2 = new Booking { Duration = 30, User = new User { Id = 2 }, StartTime = new DateTime(2055, 10, 2, 10, 0, 0) };
            bookingRep.Setup(x => x.GetBookings()).Returns(new List<Booking> { book1, book2 });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var authHelper = new Mock<IAuthenticationHelper>();
            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            var list = bookService.GetAvailableBookingTimes(30, new DateTime(2055, 10, 2));
            Assert.AreEqual(10, list.Count);
        }
        [TestMethod()]
        public void GetAvailableBookingsTest2()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            Workday day = new Workday { StartingHours = new DateTime(2055, 10, 2, 12, 0, 0), EndingHours = new DateTime(2055, 10, 2, 15, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            //Make premade bookings
            Booking book1 = new Booking { Duration = 15, User = new User { Id = 1 }, StartTime = new DateTime(2055, 10, 2, 12, 15, 0) };
            Booking book2 = new Booking { Duration = 20, User = new User { Id = 2 }, StartTime = new DateTime(2055, 10, 2, 14, 0, 0) };
            bookingRep.Setup(x => x.GetBookings()).Returns(new List<Booking> { book1, book2 });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var authHelper = new Mock<IAuthenticationHelper>();
            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            var list = bookService.GetAvailableBookingTimes(30, new DateTime(2055, 10, 2));
            Assert.AreEqual(6, list.Count);
        }
        [TestMethod]
        public void GetAvailableBookingsTest3()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            //Make available work days
            Workday day = new Workday { StartingHours = new DateTime(2055, 10, 2, 12, 0, 0), EndingHours = new DateTime(2055, 10, 2, 15, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            //Make premade bookings
            Booking book1 = new Booking { Duration = 30, User = new User { Id = 1 }, StartTime = new DateTime(2055, 10, 2, 12, 0, 0) };
            Booking book2 = new Booking { Duration = 120, User = new User { Id = 2 }, StartTime = new DateTime(2055, 10, 2, 13, 0, 0) };
            bookingRep.Setup(x => x.GetBookings()).Returns(new List<Booking> { book1, book2 });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var authHelper = new Mock<IAuthenticationHelper>();
            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            var list = bookService.GetAvailableBookingTimes(30, new DateTime(2055, 10, 2));
            Assert.AreEqual(1, list.Count);
        }
        [TestMethod]
        public void DeleteBookingWithIdMismatchThrowsError()
        {
            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            bookingRep.Setup(x => x.GetBookingById(It.IsAny<int>())).Returns(new Booking { User = new User { Id = 2 }, StartTime = DateTime.Now.AddHours(30) });
            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var result = new ValidateTokenResult { Id = 1 };
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Assert.ThrowsException<InvalidIdException>(() => bookService.DeleteBooking(2, "token"));
        }

        [TestMethod]
        public void DeleteBookingWhichIsRightBeforeTheNext24HoursThrowsException()
        {
            var rightNow = DateTime.Now;
            var booking = new Booking
            {
                Id = 2,
                User = new User { Id = 1 },
                StartTime = rightNow.AddHours(23).AddMinutes(59).AddSeconds(59)
            };
            var bookingRep = new Mock<IBookingRepository>();
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var emailService = new Mock<IEmailService>();

            var result = new ValidateTokenResult { Id = 1 };
            bookingRep.Setup(x => x.GetBookingById(It.IsAny<int>())).Returns(booking);
            timeHelper.Setup(x => x.GetCurrentTimeInDanishTime()).Returns(rightNow);
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);

            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            Assert.ThrowsException<InvalidDateException>(() => bookService.DeleteBooking(2, "token"));
        }

        [TestMethod]
        public void DeleteBookingWhichIsExactlyIn24HoursPasses()
        {
            var rightNow = DateTime.Now;
            var booking = new Booking
            {
                Id = 2,
                User = new User { Id = 1 },
                StartTime = rightNow.AddHours(24)
            };
            var bookingRep = new Mock<IBookingRepository>();
            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();

            var result = new ValidateTokenResult { Id = 1 };
            bookingRep.Setup(x => x.GetBookingById(It.IsAny<int>())).Returns(booking);
            timeHelper.Setup(x => x.GetCurrentTimeInDanishTime()).Returns(rightNow);
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result)).Returns(true);
            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, authHelper.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            bookService.DeleteBooking(2, "token");
            bookingRep.Verify(x => x.DeleteBooking(It.IsAny<Booking>()), Times.Once());
        }

        [DataRow(new string[] { "02-10-2020 08:00:00", "02-10-2020 08:15:00", "02-10-2020 09:00:00",
            "02-10-2020 09:15:00", "02-10-2020 09:30:00", "02-10-2020 09:45:00" }, 10, "02-10-2020")]
        [DataRow(new string[] { "02-10-2020 08:00:00", "02-10-2020 08:15:00", "02-10-2020 09:00:00",
            "02-10-2020 09:15:00", "02-10-2020 09:30:00", "02-10-2020 09:45:00" }, 15, "02-10-2020")]
        [DataRow(new string[] { "02-10-2020 08:00:00", "02-10-2020 09:00:00",
            "02-10-2020 09:15:00", "02-10-2020 09:30:00" }, 20, "02-10-2020")]
        [DataRow(new string[] { "02-10-2020 08:00:00", "02-10-2020 09:00:00",
            "02-10-2020 09:15:00", "02-10-2020 09:30:00" }, 30, "02-10-2020")]
        [DataRow(new string[] { "02-10-2020 09:00:00", "02-10-2020 09:15:00"}, 45, "02-10-2020")]
        [DataRow(new string[] { "02-10-2020 09:00:00"}, 60, "02-10-2020")]
        [TestMethod]
        public void BookingTimesTest(string[] inputBooking, int duration, string inputDate)
        {
            //parses input string to date
            List<DateTime> dateList = inputBooking.Select(date => DateTime.Parse(date)).ToList();
            DateTime chosenDate = DateTime.Parse(inputDate);

            //set work day with break
            var bookingRep = new Mock<IBookingRepository>();
            Workday wDay = new Workday
            {
                StartingHours = new DateTime(2020, 10, 2, 08, 0, 0, 0),
                EndingHours = new DateTime(2020, 10, 2, 10, 0, 0, 0),
                Breaks = new List<WorkBreak>
                {
                    new WorkBreak
                    {
                        BreakStart = new DateTime(2020, 10, 2, 8, 30, 0,0),
                        BreakEnd = new DateTime(2020, 10, 2, 9, 0, 0,0)
                    }
                }
            };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { wDay });

            var treatmentRep = new Mock<ITreatmentRepository>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var timeHelper = new Mock<ITimeHelper>();
            var emailService = new Mock<IEmailService>();

            BookingApplicationService bookService = new BookingApplicationService(bookingRep.Object, authHelper.Object,
                treatmentRep.Object,  timeHelper.Object, emailService.Object);

            CollectionAssert.AreEqual(dateList, bookService.GetAvailableBookingTimes(duration, chosenDate));
        }

    }
}