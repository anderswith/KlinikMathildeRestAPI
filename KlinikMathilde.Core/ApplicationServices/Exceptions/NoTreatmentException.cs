using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices.Exceptions
{
    public class NoTreatmentException: Exception
    {
        public NoTreatmentException(string message) : base(message)
        {
        }
    }
}
