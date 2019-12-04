using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices.Filtering
{
    public class FilteredList<T>
    {
        public IEnumerable<T> List { get; set; }
        public int Count { get; set; }
    }
}
