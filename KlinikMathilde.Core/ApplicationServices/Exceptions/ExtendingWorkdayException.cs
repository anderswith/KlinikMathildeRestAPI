using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class ExtendingWorkdayException: Exception
    {
        public ExtendingWorkdayException(string message) : base(message)
        {
        }
    }
}
