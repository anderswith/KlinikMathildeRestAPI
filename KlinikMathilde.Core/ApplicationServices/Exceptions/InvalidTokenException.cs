using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class InvalidTokenException: Exception
    {
        public InvalidTokenException(string message) : base(message)
        {
        }
    }
}
