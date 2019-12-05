using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KlinikMathilde.Core.DomainServices.Filtering;

namespace KlinikMathilde.Infrastructure.Data.Repositories
{
    public class UserRepository : IUserRepository

    {
        private readonly ClinicContext _dbContext;

        public UserRepository(ClinicContext context)
        {
            _dbContext = context;
        }

        public void ActivateUser(User user)
        {
            user.IsActivated = true;
            _dbContext.SaveChanges();
        }

        public User AddUser(UserCreationModel entity, byte[] hash, byte[] salt)
        {

            User addedUser = new User
            {
                Phonenumber = entity.Phonenumber,
                Email = entity.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Name = entity.Name,
                IsActivated = false
            };

            _dbContext.Users.Add(addedUser);
            _dbContext.SaveChanges();
            return addedUser;
        }

        public User UpdateUser(User toUpdate)
        {
            _dbContext.Attach(toUpdate).State = EntityState.Modified;
            _dbContext.Entry(toUpdate).Property(u => u.PasswordHash).IsModified = false;
            _dbContext.Entry(toUpdate).Property(u => u.PasswordSalt).IsModified = false;
            _dbContext.Entry(toUpdate).Property(u => u.IsAdmin).IsModified = false;
            _dbContext.Entry(toUpdate).Collection(u => u.Bookings).IsModified = false;
            _dbContext.Entry(toUpdate).Property(u => u.IsActivated).IsModified = false;
            _dbContext.Entry(toUpdate).Property(u => u.Email).IsModified = false;
            _dbContext.SaveChanges();
            return GetUserById(toUpdate.Id);

        }

        public IEnumerable<User> GetAllUsers(Filter filter)
        {
            if (filter == null)
            {
                return _dbContext.Users.Include(o => o.Bookings).ThenInclude(p => p.BookingLines).ThenInclude(t => t.Treatment);
            }
            return _dbContext.Users.Skip((filter.CurrentPage - 1) *filter.ItemsPrPage).Take(filter.ItemsPrPage).Include(o => o.Bookings).ThenInclude(p => p.BookingLines).ThenInclude(t => t.Treatment);
        }

        public User GetUserById(int id)
        {
            var foundUser = _dbContext.Users.AsNoTracking().Include(o => o.Bookings).ThenInclude(p => p.BookingLines).ThenInclude(t => t.Treatment).FirstOrDefault((user) => user.Id == id);
            return foundUser;
        }

        public User GetUserByEmail(string email)
        {
            var foundUser = _dbContext.Users.Include(o => o.Bookings).ThenInclude(p => p.BookingLines).ThenInclude(t => t.Treatment).FirstOrDefault(user => user.Email == email);
            return foundUser;
        }

        public User DeleteUser(int id)
        { 
            _dbContext.Attach(new User {Id = id}).State = EntityState.Deleted;
            _dbContext.SaveChanges();
            return GetUserById(id);
        }

        public User ResetPassword(string email, byte[] hash, byte[] salt)
        {
            var entity = _dbContext.Users.FirstOrDefault((user) => user.Email == email);
            entity.PasswordHash = hash;
            entity.PasswordSalt = salt;
            _dbContext.SaveChanges();
            return entity;
        }

        public int Count()
        {
            return _dbContext.Users.Count();
        }
    }
}
