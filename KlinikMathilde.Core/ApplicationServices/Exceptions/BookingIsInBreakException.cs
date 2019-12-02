using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class BookingIsInBreakException: Exception
    {
        public BookingIsInBreakException(string message) : base(message)
        {
        }
    }
}
