using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Helpers
{
    public interface IAuthenticationHelper
    {
        void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt);
        string GenerateToken(TokenOption option, User user);
        bool ValidateToken(TokenOption option, string token, out ValidateTokenResult result);
        bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt);
    }
}

