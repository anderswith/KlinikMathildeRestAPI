using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class NoCategoryException: Exception
    {
        public NoCategoryException(string message) : base(message)
        {
        }
    }
}
