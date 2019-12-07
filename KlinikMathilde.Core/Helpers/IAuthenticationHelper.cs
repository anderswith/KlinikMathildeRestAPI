using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Helpers
{
    public interface IAuthenticationHelper
    {
        void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt);
        string GenerateToken(User user);
        bool ValidateToken(string token, out ValidateTokenResult result);
        bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt);
    }
}

