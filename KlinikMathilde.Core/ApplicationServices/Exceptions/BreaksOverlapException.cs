using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class BreaksOverlapException: Exception
    {
        public BreaksOverlapException(string message) : base(message)
        {
        }
    }
}
