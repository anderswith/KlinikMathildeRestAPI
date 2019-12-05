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

        User GetUserById(int id, string token);
        User GetUserByEmail(string email, string token);
        User AddUser(UserCreationModel entity);
        User UpdateUser(User entity, String token);
        User DeleteUser(int id);
        void ActivateUser(string token);

        User ResetPassword(ResetPasswordModel input);
        void RequestPasswordReset(string email);

        User Login(LoginInputModel login, out string token);
        User UpdateUserAdmin(User toUpdate);
    }
}
