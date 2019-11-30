using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAllUsers();

        User AddUser(UserCreationModel entity, byte[] hash, byte[] salt);

        User UpdateUser(User entity);

        User DeleteUser(int id);

        User GetUserById(int id);
        User GetUserByEmail(string email);

        void ActivateUser(User user);

        User ResetPassword(string email, byte[] hash, byte[] salt);
    }
}
