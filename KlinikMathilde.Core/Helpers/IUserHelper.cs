using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Helpers
{
    public interface IUserHelper
    {
        string GenerateToken(TokenOption option, User user);
        bool ValidateToken(TokenOption option, string token, out ValidateTokenResult result);
    }
}
