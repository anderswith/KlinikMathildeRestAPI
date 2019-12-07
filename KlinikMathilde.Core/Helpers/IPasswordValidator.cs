using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Helpers
{
    public interface IPasswordValidator
    {
        void ValidatePassword(string pass);
    }
}
