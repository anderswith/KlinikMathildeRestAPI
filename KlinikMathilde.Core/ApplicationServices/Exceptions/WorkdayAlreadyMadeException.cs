using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class WorkdayAlreadyMadeException: Exception
    {
        public WorkdayAlreadyMadeException(string message) : base(message)
        {
        }
    }
}
