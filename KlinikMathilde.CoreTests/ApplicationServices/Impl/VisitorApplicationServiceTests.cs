using Microsoft.VisualStudio.TestTools.UnitTesting;
using KlinikMathilde.Core.ApplicationServices.Impl;
using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using KlinikMathilde.Core.Helpers;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;

namespace KlinikMathilde.Core.ApplicationServices.Impl.Tests
{
    [TestClass()]
    public class VisitorApplicationServiceTests
    {
        [TestMethod()]
        public void ThrowsExceptionIfNameIsNullOrEmptyWhenSendingMessage()
        {
            var mailService = new Mock<IEmailService>();
            IVisitorApplicationService service = new VisitorApplicationService(mailService.Object);
            MessageModel message = new MessageModel { Name = "", Message = "I really like your webpage", Email = "test@test.dk" };
            Assert.ThrowsException<NoNameException>(() => service.SendMessageFromVisitor(message));
        }
        [TestMethod()]
        public void ThrowsExceptionIfMessageIsNullOrEmptyWhenSendingMessage()
        {
            var mailService = new Mock<IEmailService>();
            IVisitorApplicationService service = new VisitorApplicationService(mailService.Object);
            MessageModel message = new MessageModel { Name = "Random name", Message = "", Email = "test@test.dk" };
            Assert.ThrowsException<InvalidContentException>(() => service.SendMessageFromVisitor(message));
        }

        [TestMethod()]
        public void CallsEmailServiceOnceWithCorrectInput()
        {
            var mailService = new Mock<IEmailService>();
            IVisitorApplicationService service = new VisitorApplicationService(mailService.Object);
            MessageModel message = new MessageModel { Name = "Random name", Message = "Message", Email = "test@test.dk" };
            service.SendMessageFromVisitor(message);
            mailService.Verify(x => x.SendMessageFromVisitor(It.IsAny<MessageModel>()), Times.Once);
        }
    }
}

