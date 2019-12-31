using System;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.DomainServices.Helpers;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace KlinikMathilde.CoreTests.ApplicationServices.Impl
{
    [TestClass()]
    public class UserApplicationServiceTests
    {

        [TestMethod()]
        public void CreateUserWithoutNameTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes= new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            UserCreationModel model = new UserCreationModel { Email = "email@email.com", Name = "", Phonenumber = 54545656, Password = "password" };
            Assert.ThrowsException<NoNameException>(() => service.AddUser(model, randomBytes, randomBytes));
        }
        [TestMethod()]
        public void CreateUserWithoutPhonenumberTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            UserCreationModel model = new UserCreationModel { Email = "email@email.com", Name = "Kaj Kajsen", Password = "password" };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.AddUser(model, randomBytes, randomBytes));
        }
        [TestMethod()]
        public void CreateUserWithWrongPhonenumberTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            UserCreationModel model = new UserCreationModel { Email = "email@email.com", Name = "Kaj Kajsen", Password = "password", Phonenumber = 433 };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.AddUser(model, randomBytes, randomBytes));
        }
        [TestMethod()]
        public void CreateUserWithInvalidEmailTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            UserCreationModel model = new UserCreationModel { Email = "email", Name = "Kaj Kajsen", Password = "password", Phonenumber = 43423233 };
            Assert.ThrowsException<InvalidEmailException>(() => service.AddUser(model, randomBytes, randomBytes));
        }
        [TestMethod()]
        public void CreateUserWithTakenEmailTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            
            userRepo.Setup(x => x.GetUserByEmail(It.IsAny<string>()))
               .Returns(new User { Email = "mail@mail.com" });
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            UserCreationModel model = new UserCreationModel { Email = "mail@mail.com", Name = "Kaj Kajsen", Password = "password", Phonenumber = 43423233 };
            Assert.ThrowsException<InvalidEmailException>(() => service.AddUser(model, randomBytes,randomBytes));
        }

        [TestMethod()]
        public void CreateUserWithInvalidEmailTest2()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            UserCreationModel model = new UserCreationModel { Email = "", Name = "Kaj Kajsen", Password = "password", Phonenumber = 43423233 };
            Assert.ThrowsException<InvalidEmailException>(() => service.AddUser(model, randomBytes, randomBytes));
        }

        [TestMethod()]
        public void RepoAddIsCalledDuringSuccesfulCreation()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            
            userRepo.Setup(x => x.AddUser(It.IsAny<UserCreationModel>(), It.IsAny<byte[]>(), It.IsAny<byte[]>()))
                .Returns(new User() {Id = 1, IsActivated = false});
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            UserCreationModel model = new UserCreationModel { Email = "mail@mail.com", Name = "Kaj Kajsen", Password = "secret132A", Phonenumber = 43423233 };
            service.AddUser(model, randomBytes, randomBytes);
            userRepo.Verify(x => x.AddUser(It.IsAny<UserCreationModel>(), It.IsAny<byte[]>(), It.IsAny<byte[]>()), Times.Once);
        }

        [TestMethod()]
        public void UpdateUserWithoutNameTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            User user = new User { Id = 1, Name = "", Phonenumber = 12121212 };
            Assert.ThrowsException<NoNameException>(() => service.UpdateUser(user));
        }
        [TestMethod()]
        public void UpdateUserWithoutPhonenumberTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            User user = new User { Id = 1, Name = "Hans" };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.UpdateUser(user));
        }
        [TestMethod()]
        public void UpdateUserWithWrongPhonenumberTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            User user = new User { Id = 1, Name = "Hans", Phonenumber = 121212 };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.UpdateUser(user));
        }

        [TestMethod()]
        public void ResetPasswordMustCallRepoOnceWithCorrectInput()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var userHelper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            
            ValidateTokenResult result = new ValidateTokenResult();
            result.Email = "testc@test.com";
            userHelper.Setup(x => x.ValidateToken(It.IsAny<TokenOption>(), It.IsAny<string>(), out result))
                .Returns(true);
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, userHelper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            ResetPasswordModel reset = new ResetPasswordModel { Email = "testc@test.com", Password = "Hanshans90", Token = "randomToken" };
            service.ResetPassword(reset, randomBytes, randomBytes);
            userRepo.Verify(x => x.ResetPassword(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<byte[]>()), Times.Once);
        }
        
        [TestMethod()]
        public void RequestResetPasswordMustCallRepoGetUserByEmailOnce()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);

            userRepo.Setup(x => x.GetUserByEmail(It.IsAny<string>())).Returns(new User { Email = "randomEmail2@mail.com", IsActivated = true });
            service.RequestPasswordReset("randomEmail2@mail.com");
            userRepo.Verify(x => x.GetUserByEmail(It.IsAny<string>()), Times.Once);
        }
        [TestMethod()]
        public void RequestResetPasswordMustCallEmailServiceOnceWithCorrectInput()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);

            userRepo.Setup(x => x.GetUserByEmail(It.IsAny<string>())).Returns(new User { Email = "randomEmail2@mail.com", IsActivated = true });
            service.RequestPasswordReset("randomEmail2@mail.com");
            userRepo.Verify(x => x.GetUserByEmail(It.IsAny<string>()), Times.Once);
        }
        [TestMethod()]
        public void UpdateUserAsAdminMustCallRepositoryOnce()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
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
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            User user = new User { Id = 1, Name = "Hans" };
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.UpdateUserAdmin(user));
        }
        [TestMethod()]
        public void UpdateUserAsAdminWithWrongPhonenumberTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            User user = new User { Id = 1, Name = "Hans", Phonenumber = 12345};
            Assert.ThrowsException<InvalidPhoneNumberException>(() => service.UpdateUserAdmin(user));
        }
        [TestMethod()]
        public void UpdateUserAsAdminWithNameEmptyTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            User user = new User { Id = 1, Name = "", Phonenumber = 12345678 };
            Assert.ThrowsException<NoNameException>(() => service.UpdateUserAdmin(user));
        }
        [TestMethod()]
        public void UpdateUserAsAdminWithNameMissingTest()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            User user = new User { Id = 1, Name = null, Phonenumber = 12345678 };
            Assert.ThrowsException<NoNameException>(() => service.UpdateUserAdmin(user));
        }

        [TestMethod()]
        public void DeleteUserAsAdminMustCallRepositoryOnce()
        {
            var timeHelper = new Mock<ITimeHelper>();
            var bookingRepo = new Mock<IBookingRepository>();
            var userRepo = new Mock<IUserRepository>();
            var helper = new Mock<IUserHelper>();
            var mailService = new Mock<IEmailService>();
            byte[] randomBytes = new byte[10];
            IUserApplicationService service = new UserApplicationService(timeHelper.Object, helper.Object, userRepo.Object, mailService.Object, bookingRepo.Object);
            User toDelete = new User { Id = 1 };
            userRepo.Setup(x => x.GetUserById(It.IsAny<int>()))
                .Returns(toDelete);
            User test = new User { Id = 1, Name = "has content", Email = "has@content", Phonenumber = 23232323, IsActivated = true };
            service.DeleteUser(test.Id);
            userRepo.Verify(x => x.DeleteUser(It.IsAny<int>()), Times.Once);
        }

    }

}