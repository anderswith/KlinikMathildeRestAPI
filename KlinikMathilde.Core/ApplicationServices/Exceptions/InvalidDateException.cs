using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class InvalidDateException: Exception
    {
        public InvalidDateException(string message) : base(message)
        {
        }
    }
}
