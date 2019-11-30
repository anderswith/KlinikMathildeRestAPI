using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices.Helpers
{
    public class ResetPasswordModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Token { get; set; }
    }
}

