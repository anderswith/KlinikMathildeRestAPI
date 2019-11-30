using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class NoNameException : Exception
    {
        public NoNameException(string message) : base(message)
        {
        }
    }
}
