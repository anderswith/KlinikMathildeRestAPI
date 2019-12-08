using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.UI.RestAPI.AuthenticationHelper
{
    public interface IAuthenticationHelper
    {
        void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt);
        string GenerateToken(User user);
        bool ValidateToken(string token, out ValidateTokenResult result);
        bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt);
    }
}

