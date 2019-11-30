using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class InvalidSectionException: Exception
    {
        public InvalidSectionException(string message) : base(message)
        {
        }
    }
}
