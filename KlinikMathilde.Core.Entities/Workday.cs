using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Entities
{
    public class Workday
    {
        public int Id { get; set; }
        public DateTime StartingHours { get; set; }
        public DateTime EndingHours { get; set; }
        public List<WorkBreak> Breaks { get; set; }
    }
}
