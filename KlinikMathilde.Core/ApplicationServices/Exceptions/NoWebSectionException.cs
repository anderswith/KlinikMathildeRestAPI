using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class NoWebSectionException: Exception
    {
        public NoWebSectionException(string message) : base(message)
        {
        }
    }
}
