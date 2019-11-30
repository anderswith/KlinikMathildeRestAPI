using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class InvalidContentException: Exception
    {
        public InvalidContentException(string message) : base(message)
        {
        }
    }
}
