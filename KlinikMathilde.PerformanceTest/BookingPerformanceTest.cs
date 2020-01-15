using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace KlinikMathilde.PerformanceTest
{
    [TestClass]
    public class BookingPerformanceTest
    {
        [TestMethod]
        public void GetAvailableBookingTimesPerformanceTest()
        {
            // Fetch data from input file
            string[] lines = System.IO.File.ReadAllLines(@"input.csv");
            var bookingList = new List<Booking>();
            for (int i = 0; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                var duration = int.Parse(values[0]);
                var hour = int.Parse(values[1]);
                var minute = int.Parse(values[2]);
                var booking = new Booking
                {
                    Duration = duration,
                    StartTime = new DateTime(2055, 10, 2, hour, minute, 0),
                    User = new User { Id = 1 }
                };
                bookingList.Add(booking);
            }

            var emailService = new Mock<IEmailService>();
            var bookingRep = new Mock<IBookingRepository>();
            var treatmentRep = new Mock<ITreatmentRepository>();
            var timeHelper = new Mock<ITimeHelper>();
            //Make available work days
            Workday day = new Workday { StartingHours = new DateTime(2055, 10, 2, 7, 0, 0), EndingHours = new DateTime(2055, 10, 2, 20, 0, 0) };
            bookingRep.Setup(x => x.GetWorkDays()).Returns(new List<Workday> { day });
            bookingRep.Setup(x => x.GetBookings()).Returns(bookingList);
            BookingApplicationService bookService = new BookingApplicationService
                (bookingRep.Object, treatmentRep.Object, timeHelper.Object, emailService.Object);
            double seconds = Timer(() => bookService.GetAvailableBookingTimes(30, new DateTime(2055, 10, 2)), 5);
            Assert.IsTrue(seconds <= 1);
        }

        public double Timer(Action method, int iterations)
        {
            double totalTime = 0;
            for (int i = 0; i < iterations; i++)
            {
                Stopwatch watch = new Stopwatch();
                watch.Start();
                method.Invoke();
                watch.Stop();
                totalTime += watch.Elapsed.TotalMilliseconds;
            }
            return (totalTime / iterations) / 1000;
        }
    }
}
