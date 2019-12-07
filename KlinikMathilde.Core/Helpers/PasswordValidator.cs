using KlinikMathilde.Core.ApplicationServices.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KlinikMathilde.Core.Helpers
{
    public class PasswordValidator : IPasswordValidator
    {
        public void ValidatePassword(string pass)
        {
            if (pass.Length < 8)
            {
                throw new InvalidPasswordException("Password is too short");
            }
            if (!pass.Any(char.IsDigit))
            {
                throw new InvalidPasswordException("Password must contain a number");
            }
            if (pass.Contains("password"))
            {
                throw new InvalidPasswordException("Password can't contain the phrase 'password'");
            }
            if (!pass.Any(char.IsUpper))
            {
                throw new InvalidPasswordException("Password must contain a capital letter");
            }
            if (!pass.Any(char.IsLower))
            {
                throw new InvalidPasswordException("Password must contain a non-capital letter");
            }
        }
    }
}
