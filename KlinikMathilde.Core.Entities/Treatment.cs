using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Entities
{
    public class Treatment
    {
        public int TreatmentId { get; set; }
        public String Name { get; set; }
        public String Description { get; set; }
        public int Duration { get; set; }
        public double Price { get; set; }
        public List<BookingLine> BookingLines { get; set; }
        public Category Category { get; set; }
        public bool IsActive { get; set; }
    }
}
