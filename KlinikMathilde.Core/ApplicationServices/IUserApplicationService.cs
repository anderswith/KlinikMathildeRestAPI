using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.DomainServices.Filtering;

namespace KlinikMathilde.Core.ApplicationServices
{
    public interface IUserApplicationService
    {
        FilteredList<User> GetAllUsers(UserFilter filter);

        User GetUserById(int id);
        User GetUserByEmail(string email);
        User AddUser(UserCreationModel entity, byte[] hash, byte[] salt);
        User UpdateUser(User entity);
        User DeleteUser(int id);
        void ActivateUser(string token);
        User ResetPassword(ResetPasswordModel input, byte[] hash, byte[] salt);
        void RequestPasswordReset(string email);
        User UpdateUserAdmin(User toUpdate);
        User GetUserWithSaltAndHash(string email);
    }
}
