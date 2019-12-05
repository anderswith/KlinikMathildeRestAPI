using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.DomainServices.Filtering;
using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class UserApplicationService : IUserApplicationService
    {
        private readonly IAuthenticationHelper _authHelper;
        private readonly IUserRepository _rep;
        private readonly IPasswordValidator _validator;
        private readonly IEmailApplicationService _emailService;

        public UserApplicationService(IAuthenticationHelper authHelper, IUserRepository rep, IPasswordValidator validator, IEmailApplicationService emailService)
        {
            _authHelper = authHelper;
            _rep = rep;
            _validator = validator;
            _emailService = emailService;
        }
        public void ActivateUser(string token)
        {
            if (!_authHelper.ValidateToken(TokenOption.Activation, token, out ValidateTokenResult result))
            {
                throw new InvalidTokenException("Token could not be validated");
            }
            User toBeActivated = _rep.GetUserByEmail(result.Email);
            if (toBeActivated == null)
            {
                throw new NoUserException("No user with given email");
            }

            _rep.ActivateUser(toBeActivated);
        }

        public User AddUser(UserCreationModel entity)
        {
            if (entity.Name == null || entity.Name == "")
            {
                throw new NoNameException("A user needs a name");
            }
            if (entity.Email == null || entity.Email == "")
            {
                throw new InvalidEmailException("A user needs an e-mail");
            }
            if (_rep.GetUserByEmail(entity.Email) != null)
            {
                throw new InvalidEmailException("This e-mail is already in use");
            }
            if (!entity.Email.Contains("@"))
            {
                throw new InvalidEmailException("Not a valid email");
            }
            //Throws an exception if the password is invalid
            _validator.ValidatePassword(entity.Password);

            if (entity.Phonenumber.ToString().Length != 8)
            {
                throw new InvalidPhoneNumberException("Invalid phonenumber");
            }

            _authHelper.CreatePasswordHash(entity.Password, out byte[] hash, out byte[] salt);
            var user = _rep.AddUser(entity, hash, salt);
            var token = _authHelper.GenerateToken(TokenOption.Activation, user);
            _emailService.SendActivationEmail(user, token);
            return user;
        }

        public User DeleteUser(int id)
        {
            return _rep.DeleteUser(id);
        }

        public FilteredList<User> GetAllUsers(UserFilter filter)
        {
            FilteredList<User> list;

            if (filter.CurrentPage == 0 || filter.ItemsPrPage == 0)
            {
                if (string.IsNullOrEmpty(filter.SearchWord))
                {
                    list = _rep.GetAllUsers(null);
                }
                else
                {
                    list = _rep.GetAllUsers(filter);
                }
            }
            else
            {
                list = _rep.GetAllUsers(filter);
            }

            foreach (var user in list.List)
            {
                RemoveSensitiveData(user);
            }

            return list;


        }

        public User GetUserByEmail(string email, string token)
        {
            if (!_authHelper.ValidateToken(TokenOption.Login, token, out ValidateTokenResult result))
            {
                throw new InvalidTokenException("Could not validate token");
            }
            if (result.Email != email)
            {
                throw new InvalidEmailException("Mismatch between emails");
            }
            var foundUser = _rep.GetUserByEmail(email);
            if (foundUser != null)
            {
                RemoveSensitiveData(foundUser);
            }
            return foundUser;
        }

        public User GetUserById(int id, string token)
        {
            // Uses the validateToken method to get the ID 
            _authHelper.ValidateToken(TokenOption.Login, token, out ValidateTokenResult result);
            if (result.Id != id)
            {
                throw new InvalidIdException("Mismatch between ID's");
            }

            var foundUser = _rep.GetUserById(id);
            if (foundUser != null)
            {
                RemoveSensitiveData(foundUser);
            }
            if (foundUser == null)
            {
                throw new NoUserException("No user with the given ID");
            }
            return foundUser;
        }

        public User Login(LoginInputModel login, out string token)
        {
            var user = _rep.GetUserByEmail(login.Email);
            // check if username exists
            if (user == null || !user.IsActivated)
            {
                throw new NoUserException("No user with the given email");
            }

            // check if password is correct
            if (!_authHelper.VerifyPasswordHash(login.Password, user.PasswordHash, user.PasswordSalt))
            {
                throw new InvalidPasswordException("Incorrect password");
            }

            RemoveSensitiveData(user);

            token = _authHelper.GenerateToken(TokenOption.Login, user);
            return user;
        }

        public void RequestPasswordReset(string email)
        {
            var user = _rep.GetUserByEmail(email);
            if (user == null)
            {
                throw new InvalidOperationException("No user with given e-mail");
            }
            if (!user.IsActivated)
            {
                throw new InvalidOperationException("The user has not been activated yet");
            }
            string token = _authHelper.GenerateToken(TokenOption.Reset, user);
            _emailService.SendPasswordReset(user.Email, token);
        }

        public User ResetPassword(ResetPasswordModel input)
        {
            //Throws an exception if the password is invalid
            _validator.ValidatePassword(input.Password);

            if (!_authHelper.ValidateToken(TokenOption.Reset, input.Token, out ValidateTokenResult result))
            {
                throw new InvalidOperationException("Invalid token");
            }
            if (result.Email != input.Email)
            {
                throw new InvalidOperationException("Inconsistency between emails input");
            }
            _authHelper.CreatePasswordHash(input.Password, out byte[] hash, out byte[] salt);

            return _rep.ResetPassword(result.Email, hash, salt);
        }

        public User UpdateUser(User entity, String token)
        {
            if (entity.Name == null || entity.Name == "")
            {
                throw new NoNameException("A user needs a name");
            }

            if (entity.Phonenumber.ToString().Length != 8)
            {
                throw new InvalidPhoneNumberException("Invalid phonenumber");
            }
            // Gets the token claims - used for later check
            _authHelper.ValidateToken(TokenOption.Login, token, out ValidateTokenResult result);
            if (result.Email != entity.Email)
            {
                throw new InvalidEmailException("The token and user doesn't share the same e-mail address");
            }
            var dbUser = _rep.GetUserById(entity.Id);
            if (dbUser.Email != entity.Email && dbUser.Id != entity.Id)
            {
                throw new InvalidEmailException("Mismatch between ID and email");
            }
            return _rep.UpdateUser(entity);
        }

        public void RemoveSensitiveData(User user)
        {
            // Remove all sensitive information
            if (user.Bookings != null)
            {
                var now = DateTime.Now.ToUniversalTime();
                var denmarkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
                var danishTimeNow = TimeZoneInfo.ConvertTimeFromUtc(now, denmarkTimeZone);

                List<Booking> bookingsToDelete = new List<Booking>();
                foreach (var booking in user.Bookings)
                {
                    if(booking.StartTime <= danishTimeNow)
                    {
                        bookingsToDelete.Add(booking);
                        continue;
                    }
                    // Remove the nested user object
                    booking.User = null;
                    // Remove the current treatment price
                    foreach (var bookingLine in booking.BookingLines)
                    {
                        bookingLine.Treatment.Price = 0;
                    }
                }
                if(bookingsToDelete.Count > 0)
                {
                    foreach (var booking in bookingsToDelete)
                    {
                        user.Bookings.Remove(booking);
                    }
                }
            }
            // Remove hash and salt from entity
            user.PasswordHash = null;
            user.PasswordSalt = null;
        }

        public User UpdateUserAdmin(User toUpdate)
        {
            if (toUpdate.Phonenumber.ToString().Length < 6)
            {
                throw new InvalidPhoneNumberException("Invalid phonenumber");
            }

            if (String.IsNullOrEmpty(toUpdate.Name))
            {
                throw new NoNameException("A user needs a name");
            }

            return _rep.UpdateUser(toUpdate);
        }

    }
}
