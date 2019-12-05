using Microsoft.VisualStudio.TestTools.UnitTesting;
using KlinikMathilde.Core.ApplicationServices.Impl;
using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.DomainServices;
using Moq;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl.Tests
{
    [TestClass()]
    public class UserApplicationServiceTests
    {

        [TestMethod()]
        public void CreateUserWithoutNameTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            UserCreationModel model = new UserCreationModel { Email = "email@email.com", Name = "", Phonenumber = 54545656, Password = "password" };
            Assert.ThrowsException<NoNameException>(() => service.AddUser(model));
        }
        [TestMethod()]
        public void CreateUserWithoutPhonenumberTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            UserCreationModel model = new UserCreationModel { Email = "email@email.com", Name = "Kaj Kajsen", Password = "password" };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.AddUser(model));
        }
        [TestMethod()]
        public void CreateUserWithWrongPhonenumberTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            UserCreationModel model = new UserCreationModel { Email = "email@email.com", Name = "Kaj Kajsen", Password = "password", Phonenumber = 433 };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.AddUser(model));
        }
        [TestMethod()]
        public void CreateUserWithInvalidEmailTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            UserCreationModel model = new UserCreationModel { Email = "email", Name = "Kaj Kajsen", Password = "password", Phonenumber = 43423233 };
            Assert.ThrowsException<InvalidEmailException>(() => service.AddUser(model));
        }
        [TestMethod()]
        public void CreateUserWithTakenEmailTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();
            userRepo.Setup(x => x.GetUserByEmail(It.IsAny<string>()))
               .Returns(new User { Email = "mail@mail.com" });
            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            UserCreationModel model = new UserCreationModel { Email = "mail@mail.com", Name = "Kaj Kajsen", Password = "password", Phonenumber = 43423233 };
            Assert.ThrowsException<InvalidEmailException>(() => service.AddUser(model));
        }

        [TestMethod()]
        public void CreateUserWithInvalidEmailTest2()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            UserCreationModel model = new UserCreationModel { Email = "", Name = "Kaj Kajsen", Password = "password", Phonenumber = 43423233 };
            Assert.ThrowsException<InvalidEmailException>(() => service.AddUser(model));
        }
        [TestMethod()]
        public void PasswordValidatorIsCalledOnceDuringCreation()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            UserCreationModel model = new UserCreationModel { Email = "mail@mail.com", Name = "Kaj Kajsen", Password = "password", Phonenumber = 43423233 };
            service.AddUser(model);
            validator.Verify(x => x.ValidatePassword(It.IsAny<string>()), Times.Once);
        }
        [TestMethod()]
        public void RepoAddIsCalledDuringSuccesfulCreation()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            UserCreationModel model = new UserCreationModel { Email = "mail@mail.com", Name = "Kaj Kajsen", Password = "secret132A", Phonenumber = 43423233 };
            service.AddUser(model);
            userRepo.Verify(x => x.AddUser(It.IsAny<UserCreationModel>(), It.IsAny<byte[]>(), It.IsAny<byte[]>()), Times.Once);
        }

        [TestMethod()]
        public void UpdateUserWithoutNameTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();
            ValidateTokenResult tokenResult;
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out tokenResult))
    .Returns(true);

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User user = new User { Id = 1, Name = "", Phonenumber = 12121212 };
            Assert.ThrowsException<NoNameException>(() => service.UpdateUser(user, "token"));
        }
        [TestMethod()]
        public void UpdateUserWithoutPhonenumberTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User user = new User { Id = 1, Name = "Hans" };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.UpdateUser(user, "token"));
        }
        [TestMethod()]
        public void UpdateUserWithWrongPhonenumberTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User user = new User { Id = 1, Name = "Hans", Phonenumber = 121212 };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.UpdateUser(user, "token"));
        }

        [TestMethod()]
        public void ResetPasswordMustCallRepoOnceWithCorrectInput()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            ResetPasswordModel reset = new ResetPasswordModel { Email = "testc@test.com", Password = "Hanshans90", Token = "randomToken" };
            ValidateTokenResult result = new ValidateTokenResult();
            result.Email ="testc@test.com";
            byte[] hash;
            byte[] salt;
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result))
            .Returns(true);
            authHelper.Setup(x => x.CreatePasswordHash(It.IsAny<string>(), out hash, out salt));
            service.ResetPassword(reset);
            userRepo.Verify(x => x.ResetPassword(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<byte[]>()), Times.Once);
        }
        [TestMethod()]
        public void ResetPasswordMustCallValidateTokenOnceWithCorrectInput()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            ResetPasswordModel reset = new ResetPasswordModel { Email = "testc@test.com", Password = "Hanshans90", Token = "randomToken" };
            ValidateTokenResult result = new ValidateTokenResult();
            result.Email = "testc@test.com";
            byte[] hash;
            byte[] salt;
            authHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result))
            .Returns(true);
            authHelper.Setup(x => x.CreatePasswordHash(It.IsAny<string>(), out hash, out salt));
            service.ResetPassword(reset);
            authHelper.Verify(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result), Times.Once);
        }


        [TestMethod()]
        public void RequestResetPasswordMustCallRepoGetUserByEmailOnce()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);

            userRepo.Setup(x => x.GetUserByEmail(It.IsAny<string>())).Returns(new User { Email = "randomEmail2@mail.com", IsActivated = true });
            authHelper.Setup(x => x.GenerateToken(It.IsAny<TokenOption>(), It.IsAny<User>()))
          .Returns("Token");
            service.RequestPasswordReset("randomEmail2@mail.com");
            userRepo.Verify(x => x.GetUserByEmail(It.IsAny<string>()), Times.Once);
        }
        [TestMethod()]
        public void RequestResetPasswordMustCallEmailServiceOnceWithCorrectInput()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);

            userRepo.Setup(x => x.GetUserByEmail(It.IsAny<string>())).Returns(new User { Email = "randomEmail2@mail.com", IsActivated = true });
            authHelper.Setup(x => x.GenerateToken(It.IsAny<TokenOption>(), It.IsAny<User>()))
          .Returns("Token");
            service.RequestPasswordReset("randomEmail2@mail.com");
            userRepo.Verify(x => x.GetUserByEmail(It.IsAny<string>()), Times.Once);
        }
        [TestMethod()]
        public void UpdateUserAsAdminMustCallRepositoryOnce()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();
            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User toUpdate = new User { Id = 1};
            userRepo.Setup(x => x.GetUserById(It.IsAny<int>()))
                .Returns(toUpdate);
            User test = new User { Id = 1, Name = "has content", Email = "has@content", Phonenumber = 23232323, IsActivated = true };
            service.UpdateUserAdmin(test);
            userRepo.Verify(x => x.UpdateUser(It.IsAny<User>()), Times.Once);
        }
        [TestMethod()]
        public void UpdateUserAsAdminWithoutPhonenumberTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User user = new User { Id = 1, Name = "Hans" };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.UpdateUserAdmin(user));
        }
        [TestMethod()]
        public void UpdateUserAsAdminWithWrongPhonenumberTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User user = new User { Id = 1, Name = "Hans", Phonenumber = 12345};
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.UpdateUserAdmin(user));
        }
        [TestMethod()]
        public void UpdateUserAsAdminWithNameEmptyTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User user = new User { Id = 1, Name = "", Phonenumber = 12345678 };
            Assert.ThrowsException<NoNameException>(() => service.UpdateUserAdmin(user));
        }
        [TestMethod()]
        public void UpdateUserAsAdminWithNameMissingTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User user = new User { Id = 1, Name = null, Phonenumber = 12345678 };
            Assert.ThrowsException<NoNameException>(() => service.UpdateUserAdmin(user));
        }
        [TestMethod()]
        public void UpdateUserAsAdminEmailMissingAtTest()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();

            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User user = new User { Id = 1, Name = "has content", Phonenumber = 12345678, Email = "missingat"};
            Assert.ThrowsException<InvalidEmailException>(() => service.UpdateUserAdmin(user));
        }
        [TestMethod()]
        public void DeleteUserAsAdminMustCallRepositoryOnce()
        {
            var userRepo = new Mock<IUserRepository>();
            var validator = new Mock<IPasswordValidator>();
            var authHelper = new Mock<IAuthenticationHelper>();
            var mailService = new Mock<IEmailApplicationService>();
            IUserApplicationService service = new UserApplicationService(authHelper.Object, userRepo.Object, validator.Object, mailService.Object);
            User toDelete = new User { Id = 1 };
            userRepo.Setup(x => x.GetUserById(It.IsAny<int>()))
                .Returns(toDelete);
            User test = new User { Id = 1, Name = "has content", Email = "has@content", Phonenumber = 23232323, IsActivated = true };
            service.DeleteUser(test.Id);
            userRepo.Verify(x => x.DeleteUser(It.IsAny<int>()), Times.Once);
        }

    }

}