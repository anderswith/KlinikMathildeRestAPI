using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class NoUserException: Exception
    {
        public NoUserException(string message) : base(message)
        {
        }
    }
}
