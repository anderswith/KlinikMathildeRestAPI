using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class InvalidEmailException: Exception
    {
        public InvalidEmailException(string message) : base(message)
        {
        }
    }
}
