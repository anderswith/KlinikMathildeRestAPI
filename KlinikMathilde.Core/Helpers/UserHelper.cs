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
    public class UserHelper : IUserHelper
    {
        private readonly byte[] _secretBytesForActivation;
        private readonly byte[] _secretBytesForReset;
        public UserHelper(byte[] secretForActivation, byte[] secretForReset)
        {
            _secretBytesForActivation = secretForActivation;
            _secretBytesForReset = secretForReset;
        }

        public string GenerateToken(TokenOption option, User user)
        {
            SymmetricSecurityKey chosenKey = null;
            var expireTime = DateTime.Now;
            switch (option)
            {
                case TokenOption.Activation:
                    chosenKey = new SymmetricSecurityKey(_secretBytesForActivation);
                    expireTime = DateTime.Now.AddDays(7);
                    break;
                case TokenOption.Reset:
                    chosenKey = new SymmetricSecurityKey(_secretBytesForReset);
                    expireTime = DateTime.Now.AddMinutes(30);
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
                    key = new SymmetricSecurityKey(_secretBytesForActivation);
                    break;
                case TokenOption.Reset:
                    key = new SymmetricSecurityKey(_secretBytesForReset);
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
