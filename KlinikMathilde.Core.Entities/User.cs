using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Phonenumber { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public bool IsAdmin { get; set; }
        public List<Booking> Bookings { get; set; }
        public bool IsActivated { get; set; }
    }
}
