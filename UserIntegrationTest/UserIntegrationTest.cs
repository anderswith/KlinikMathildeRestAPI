using System;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using KlinikMathilde.Infrastructure.Data;
using KlinikMathilde.Infrastructure.Data.Repositories;
using KlinikMathilde.UI.RestAPI.Helper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace KlinikMathilde.IntegrationTest
{
    [TestClass]
    public class UserIntegrationTest
    {
        [TestMethod]
        public void CreateUserIntegrationTest()
        {
            Byte[] secretBytesForLogin = new byte[40];
            Byte[] secretBytesForConfirmation = new byte[40];
            Byte[] secretBytesForReset = new byte[40];
            Random rand = new Random();
            rand.NextBytes(secretBytesForLogin);
            rand.NextBytes(secretBytesForConfirmation);
            rand.NextBytes(secretBytesForReset);
            //
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();
            try
            {
                var options = new DbContextOptionsBuilder<ClinicContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ClinicContext(options))
                {
                    var timeHelper = new Mock<ITimeHelper>();
                    var bookingRepo = new Mock<IBookingRepository>();     
                    context.Database.EnsureCreated();
                    IUserRepository rep = new UserRepository(context);
                    var email = new Mock<IEmailService>();
                    IUserHelper helper = new UserHelper(secretBytesForConfirmation, secretBytesForReset);
                    IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper, rep, email.Object, bookingRepo.Object);
                    IAuthenticationHelper authHelper = new AuthenticationHelper(secretBytesForLogin);
                    string password = "chosenPassword32";
                    authHelper.CreatePasswordHash(password, out var hash, out var salt);
                    var createdUser = service.AddUser(new UserCreationModel
                    { Email = "test@test.com", Name = "User", Password = password, Phonenumber=12122121 }, hash, salt);
                    // Tests that the user gets the right id
                    Assert.AreEqual(1, createdUser.Id);
                    // Verifies that the send confirmation method is called once
                    email.Verify(x => x.SendActivationEmail(It.IsAny<User>(), It.IsAny<String>()), Times.Once);
                    // Checks that a new user isn't activated
                    Assert.AreEqual(false, createdUser.IsActivated);
                    // Checks that the new user gets the right password hash 
                    var userObject = service.GetUserWithSaltAndHash(createdUser.Email);
                    Assert.AreEqual(true, authHelper.VerifyPasswordHash(password, userObject.PasswordHash, userObject.PasswordSalt));
                }
            }
            finally
            {
                connection.Close();
            }
        }
        [TestMethod]
        public void ActivateUserIntegrationTest()
        {
            Byte[] secretBytesForLogin = new byte[40];
            Byte[] secretBytesForConfirmation = new byte[40];
            Byte[] secretBytesForReset = new byte[40];
            Random rand = new Random();
            rand.NextBytes(secretBytesForLogin);
            rand.NextBytes(secretBytesForConfirmation);
            rand.NextBytes(secretBytesForReset);
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();
            try
            {
                var options = new DbContextOptionsBuilder<ClinicContext>()
                    .UseSqlite(connection)
                    .Options;
                using (var context = new ClinicContext(options))
                {
                    string generatedToken = null;
                    context.Database.EnsureCreated();
                    IUserRepository rep = new UserRepository(context);
                    var email = new Mock<IEmailService>();
                    email.Setup(x => x.SendActivationEmail(It.IsAny<User>(), It.IsAny<string>()))
                        .Callback((User user, string token) => generatedToken = token);
                    IAuthenticationHelper helper = new AuthenticationHelper
                        (secretBytesForLogin);
                    IUserHelper userHelper = new UserHelper(secretBytesForConfirmation, secretBytesForReset);
                    var timeHelper = new Mock<ITimeHelper>();
                    var bookingRepo = new Mock<IBookingRepository>();
                    IUserApplicationService service = new UserApplicationService(timeHelper.Object, userHelper, rep, email.Object, bookingRepo.Object);
                    string password = "chosenPassword32";
                    helper.CreatePasswordHash(password, out var hash, out var salt);
                    var createdUser = service.AddUser(new UserCreationModel
                    { Email = "test@test.com", Name = "User", Password = password, Phonenumber = 12122121 }, hash, salt);
                    // Makes sure the createdUser isn't activated
                    Assert.AreEqual(false, createdUser.IsActivated);
                    // Uses the generated token to activate user
                    service.ActivateUser(generatedToken);
                    // Retrieves user again from SQL Lite DB 
                    var dbUser = service.GetUserByEmail(createdUser.Email);
                    //Makes sure it is now activated
                    Assert.AreEqual(true, dbUser.IsActivated);
                }
            }
            finally
            {
                connection.Close();
            }
        }
        [TestMethod]
        public void ChangePasswordIntegrationTest()
        {
            Byte[] secretBytesForLogin = new byte[40];
            Byte[] secretBytesForConfirmation = new byte[40];
            Byte[] secretBytesForReset = new byte[40];
            Random rand = new Random();
            rand.NextBytes(secretBytesForLogin);
            rand.NextBytes(secretBytesForConfirmation);
            rand.NextBytes(secretBytesForReset);
            //
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();
            try
            {
                var options = new DbContextOptionsBuilder<ClinicContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ClinicContext(options))
                {
                    string generatedToken = null;
                    string activationToken = null;
                    context.Database.EnsureCreated();
                    UserRepository rep = new UserRepository(context);
                    var email = new Mock<IEmailService>();
                    email.Setup(x => x.SendActivationEmail(It.IsAny<User>(), It.IsAny<string>()))
                   .Callback((User user, string token) => activationToken = token);
                    email.Setup(x => x.SendPasswordReset(It.IsAny<string>(), It.IsAny<string>()))
                   .Callback((string chosenEmail, string token) => generatedToken = token);
                    AuthenticationHelper helper = new AuthenticationHelper(secretBytesForLogin);
                    UserHelper userHelper = new UserHelper(secretBytesForConfirmation, secretBytesForReset);
                    var timeHelper = new Mock<ITimeHelper>();
                    var bookingRepo = new Mock<IBookingRepository>();
                    UserApplicationService service = new UserApplicationService(timeHelper.Object, userHelper, rep, email.Object, bookingRepo.Object);

                    string password = "chosenPassword32";
                    helper.CreatePasswordHash(password, out var hash, out var salt);
                    var createdUser = service.AddUser(new UserCreationModel
                    { Email = "test@test.com", Name = "User", Password = password, Phonenumber = 12122121 }, hash, salt);
                    // Makes sure the old password is stored correctly
                    var userObject = service.GetUserWithSaltAndHash(createdUser.Email);
                    Assert.AreEqual(true, helper.VerifyPasswordHash(password, userObject.PasswordHash, userObject.PasswordSalt));
                    // Activate user
                    service.ActivateUser(activationToken);
                    //Request a password change
                    service.RequestPasswordReset(createdUser.Email);
                    email.Verify(x => x.SendPasswordReset(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
                    // Uses the generated token to activate user
                    string newPassword = "1234qQqQq";
                    helper.CreatePasswordHash(newPassword, out var newHash, out var newSalt);
                    ResetPasswordModel resetter = new ResetPasswordModel { Password = newPassword, Token = generatedToken, Email = createdUser.Email };
                    service.ResetPassword(resetter, newHash, newSalt);
                    // Retrieves user again from SQL Lite DB 
                    var dbUser = service.GetUserWithSaltAndHash(createdUser.Email);
                    Assert.AreEqual(true,helper.VerifyPasswordHash(newPassword, dbUser.PasswordHash, dbUser.PasswordSalt));
                }
            }
            finally
            {
                connection.Close();
            }
        }
    }
}

