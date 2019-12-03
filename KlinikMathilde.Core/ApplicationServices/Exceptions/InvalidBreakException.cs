using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class InvalidBreakException: Exception
    {
        public InvalidBreakException(string message) : base(message)
        {
        }
    }
}
