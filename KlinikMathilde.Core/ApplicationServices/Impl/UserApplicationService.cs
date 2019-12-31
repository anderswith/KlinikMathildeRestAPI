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
        private readonly IUserHelper _userHelper;
        private readonly IUserRepository _rep;
        private readonly IEmailService _emailService;
        private readonly IBookingRepository _bookingRep;
        private readonly ITimeHelper _timeHelper;

        public UserApplicationService(ITimeHelper timeHelper, IUserHelper userHelper, IUserRepository rep, IEmailService emailService, IBookingRepository bookRep)
        {
            _userHelper = userHelper;
            _rep = rep;
            _emailService = emailService;
            _bookingRep = bookRep;
            _timeHelper = timeHelper;
        }
        public void ActivateUser(string token)
        {
            if (!_userHelper.ValidateToken(TokenOption.Activation, token, out ValidateTokenResult result))
            {
                throw new InvalidTokenException("Den medsendte token kan ikke valideres");
            }
            var toBeActivated = _rep.GetUserByEmail(result.Email);
            if (toBeActivated == null)
            {
                throw new NoUserException("Ingen bruger med den pågældende e-mail");
            }

            _rep.ActivateUser(toBeActivated);
        }

        public User AddUser(UserCreationModel entity, byte[] hash, byte[] salt)
        {
            if (string.IsNullOrEmpty(entity.Name))
            {
                throw new NoNameException("En bruger skal have et navn");
            }
            if (string.IsNullOrEmpty(entity.Email))
            {
                throw new InvalidEmailException("En bruger skal have e-mail");
            }
            if (_rep.GetUserByEmail(entity.Email) != null)
            {
                throw new InvalidEmailException("Den pågældende e-mail er allerede i brug");
            }
            if (!entity.Email.Contains("@"))
            {
                throw new InvalidEmailException("Ikke en gyldig e-mail");
            }
            
            if (entity.Phonenumber.ToString().Length != 8)
            {
                throw new InvalidPhoneNumberException("Ikke et gyldigt telefonnummer");
            }

            var user = _rep.AddUser(entity, hash, salt);
            RemoveSensitiveData(user);
            var token = _userHelper.GenerateToken(TokenOption.Activation, user);
            _emailService.SendActivationEmail(user, token);
            return user;
        }

        public User DeleteUser(int id)
        {
            var user = _rep.GetUserById(id);
            if(user == null)
            {
                throw new InvalidIdException("Ingen bruger med det pågældende ID");
            }
            var toDelete = new List<Booking>();
            if (user.Bookings != null && user.Bookings.Count > 0)
            {
                foreach (var booking in user.Bookings)
                {
                    if(booking.StartTime.Date > _timeHelper.GetCurrentTimeInDanishTime().Date)
                    {
                        toDelete.Add(booking);
                    }
                }
            }
            if (toDelete.Count > 0)
            {
                _bookingRep.DeleteBookings(toDelete);
            }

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

        public User GetUserById(int id)
        {
            var foundUser = _rep.GetUserById(id);
            if (foundUser != null)
            {
                RemoveSensitiveData(foundUser);
            }
            if (foundUser == null)
            {
                throw new NoUserException("Ingen bruger med det pågældende id");
            }
            return foundUser;
        }

        public User GetUserByEmail(string email)
        {
            var foundUser = _rep.GetUserByEmail(email);
            if (foundUser != null)
            {
                RemoveSensitiveData(foundUser);
            }
            return foundUser;
        }

        public void RequestPasswordReset(string email)
        {
            var user = _rep.GetUserByEmail(email);
            if (user == null)
            {
                throw new InvalidOperationException("Ingen bruger med den pågældende e-mail");
            }
            if (!user.IsActivated)
            {
                throw new InvalidOperationException("Brugeren er ikke aktiveret endnu");
            }
            var token = _userHelper.GenerateToken(TokenOption.Reset, user);
            _emailService.SendPasswordReset(user.Email, token);
        }

        public User ResetPassword(ResetPasswordModel input, byte[] hash, byte[] salt)
        {

            if (!_userHelper.ValidateToken(TokenOption.Reset, input.Token, out ValidateTokenResult result))
            {
                throw new InvalidOperationException("Ugyldig token");
            }
            if (result.Email != input.Email)
            {
                throw new InvalidOperationException("Uoverensstemmelse mellem e-mails");
            }
            return _rep.ResetPassword(result.Email, hash, salt);
        }

        public User UpdateUser(User entity)
        {
            if (string.IsNullOrEmpty(entity.Name))
            {
                throw new NoNameException("En bruger skal have et navn");
            }

            if (entity.Phonenumber.ToString().Length != 8)
            {
                throw new InvalidPhoneNumberException("Ugyldigt telefonnummer");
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

                var bookingsToDelete = new List<Booking>();
                foreach (var booking in user.Bookings)
                {
                    if (booking.StartTime <= danishTimeNow)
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
                if (bookingsToDelete.Count > 0)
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
                throw new InvalidPhoneNumberException("Ugyldigt telefonnnummer");
            }

            if (string.IsNullOrEmpty(toUpdate.Name))
            {
                throw new NoNameException("En bruger skal have et navn");
            }
            return _rep.UpdateUser(toUpdate);
        }

        public User GetUserWithSaltAndHash(string email)
        {
            return _rep.GetUserByEmail(email);
        }
    }
}
