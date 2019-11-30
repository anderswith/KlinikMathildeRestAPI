using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class InvalidIdException: Exception
    {
        public InvalidIdException(string message) : base(message)
        {
        }
    }
}
