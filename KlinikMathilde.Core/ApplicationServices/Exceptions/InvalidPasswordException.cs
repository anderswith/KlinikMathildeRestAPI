using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class InvalidPasswordException: Exception
    {
        public InvalidPasswordException(string message) : base(message)
        {
        }
    }
}
