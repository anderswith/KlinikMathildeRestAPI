using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices.Helpers
{
    public class UserCreationModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int Phonenumber { get; set; }
        public string Password { get; set; }
    }
}
