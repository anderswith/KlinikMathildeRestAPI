using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public List<BookingLine> BookingLines { get; set; }
        public DateTime StartTime { get; set; }
        public int Duration { get; set; }
        public double TotalPrice { get; set; }
        public User User { get; set; }
        public DateTime BookingDate{ get; set; }
    }
}
