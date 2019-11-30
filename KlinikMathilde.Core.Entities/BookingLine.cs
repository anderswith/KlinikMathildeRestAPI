using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Entities
{
    public class BookingLine
    {
        public int TreatmentId { get; set; }
        public Treatment Treatment { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        public double Price { get; set; }
    }
}
