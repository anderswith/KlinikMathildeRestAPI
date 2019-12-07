using KlinikMathilde.Core.Entities;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;

namespace KlinikMathilde.Core.Helpers
{
    public class AuthenticationHelper : IAuthenticationHelper
    {
        private readonly byte[] secretBytes;
        private readonly byte[] secretBytesForActivation;
        private readonly byte[] secretBytesForReset;
        public AuthenticationHelper(byte[] secret, byte[] secretForActivation, byte[] secretForReset)
        {
            secretBytes = secret;
            secretBytesForActivation = secretForActivation;
            secretBytesForReset = secretForReset;
        }

        // This method computes a hashed and salted password using the HMACSHA512 algorithm.
        // The HMACSHA512 class computes a Hash-based Message Authentication Code (HMAC) using 
        // the SHA512 hash function. When instantiated with the parameterless constructor (as
        // here) a randomly Key is generated. This key is used as a password salt.

        // The computation is performed as shown below:
        //   passwordHash = SHA512(password + Key)

        // A password salt randomizes the password hash so that two identical passwords will
        // have significantly different hash values. This protects against sophisticated attempts
        // to guess passwords, such as a rainbow table attack.
        // The password hash is 512 bits (=64 bytes) long.
        // The password salt is 1024 bits (=128 bytes) long.
        public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }

        // This method verifies that the password entered by a user corresponds to the stored
        // password hash for this user. The method computes a Hash-based Message Authentication
        // Code (HMAC) using the SHA512 hash function. The inputs to the computation is the
        // password entered by the user and the stored password salt for this user. If the
        // computed hash value is identical to the stored password hash, the password entered
        // by the user is correct, and the method returns true.
        public bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512(storedSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != storedHash[i]) return false;
                }
            }
            return true;
        }

        // This method generates and returns a JWT token for a user.
        public string GenerateToken(TokenOption option, User user)
        {
            SymmetricSecurityKey chosenKey = null;
            var expireTime = DateTime.Now;
            switch (option)
            {
                case TokenOption.Activation:
                    chosenKey = new SymmetricSecurityKey(secretBytesForActivation);
                    expireTime = DateTime.Now.AddDays(7);
                    break;
                case TokenOption.Reset:
                    chosenKey = new SymmetricSecurityKey(secretBytesForReset);
                    expireTime = DateTime.Now.AddMinutes(30);
                    break;
                case TokenOption.Login:
                    chosenKey = new SymmetricSecurityKey(secretBytes);
                    expireTime = DateTime.Now.AddMinutes(10);
                    break;
                default:
                    break;
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            if (user.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Administrator"));
            }

            var token = new JwtSecurityToken(
                new JwtHeader(new SigningCredentials(
                    chosenKey,
                    SecurityAlgorithms.HmacSha256)),
                new JwtPayload(null, // issuer - not needed (ValidateIssuer = false)
                               null, // audience - not needed (ValidateAudience = false)
                               claims.ToArray(),
                               DateTime.Now,               // notBefore
                               expireTime));  // expires

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        public bool ValidateToken(TokenOption option, string token, out ValidateTokenResult result)
        {
            SymmetricSecurityKey key = null;
            switch (option)
            {
                case TokenOption.Activation:
                    key = new SymmetricSecurityKey(secretBytesForActivation);
                    break;
                case TokenOption.Reset:
                    key = new SymmetricSecurityKey(secretBytesForReset);
                    break;
                case TokenOption.Login:
                    key = new SymmetricSecurityKey(secretBytes);
                    break;
                default:
                    break;
            }
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                //ValidAudience = "TodoApiClient",
                ValidateIssuer = false,
                //ValidIssuer = "TodoApi",
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateLifetime = true, //validate the expiration and not before values in the token
                ClockSkew = TimeSpan.FromMinutes(5) //5 minute tolerance for the expiration date
            };
            SecurityToken validatedToken;
            try
            {
                IPrincipal principal = tokenHandler.ValidateToken(token, validationParameters, out validatedToken);
                var identity = (ClaimsIdentity)principal.Identity;
                IEnumerable<Claim> claims = identity.Claims;
                // Gets the email claim
                var allClaims = claims.ToList();
                var email = allClaims[1].Value;
                var id = allClaims[2].Value;
                var role = allClaims[3].Value;
                result = new ValidateTokenResult { Role = role, Email = email, Id = System.Convert.ToInt32(id) };
                return true;
            }
            catch
            {
                result = null;
                return false;
            }
        }
    }
}
