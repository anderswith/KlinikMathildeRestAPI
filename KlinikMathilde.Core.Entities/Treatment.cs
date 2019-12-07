using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Entities
{
    public class Treatment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public double Price { get; set; }
        public List<BookingLine> BookingLines { get; set; }
        public Category Category { get; set; }
        public bool IsActive { get; set; }
    }
}
