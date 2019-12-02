using Microsoft.VisualStudio.TestTools.UnitTesting;
using KlinikMathilde.Core.ApplicationServices.Impl;
using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using Moq;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl.Tests
{
    [TestClass()]
    public class TreatmentApplicationServiceTests
    {
        [TestMethod]
        public void GetTreatmentsMustCallRepositoryOnce()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            service.GetTreatments("Name");
            treatmentRepo.Verify(x => x.GetTreatments(), Times.Once());
        }
        [TestMethod()]
        public void UpdateTreatmentMustUpdateMethodInRepositoryOnce()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment newTreatment = new Treatment{Id = 1};
            treatmentRepo.Setup(x => x.GetTreatmentById(It.IsAny<int>()))
                .Returns(newTreatment);
            Treatment test = new Treatment { Id = 1, Name = "has content", Description = "has content", Duration = 20, Price = 10, Category = new Category(), IsActive = true};
            service.UpdateTreatment(test);
            treatmentRepo.Verify(x => x.UpdateTreatment(It.IsAny<Treatment>()), Times.Once);
        }
        [TestMethod()]
        public void UpdateTreatmentWithCategoryMissingException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 20, Price = 10, Category = null, IsActive = true};
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        
        [TestMethod()]
        public void UpdateTreatmentWithPriceIsZeroException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 20, Price = 0, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        [TestMethod()]
        public void UpdateTreatmentWithPriceIsMinusException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 20, Price = -2, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        [TestMethod()]
        public void UpdateTreatmentWithDurationIsZeroException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 0, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        [TestMethod()]
        public void UpdateTreatmentWithDurationIsMinusException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = -2, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        [TestMethod()]
        public void UpdateTreatmentWithDescriptionMissingException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = null, Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        [TestMethod()]
        public void UpdateTreatmentWithDescriptionEmptyException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "", Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        [TestMethod()]
        public void UpdateTreatmentWithNameEmptyException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "", Description = "has content", Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        [TestMethod()]
        public void UpdateTreatmentWithNameMissingException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = null, Description = "has content", Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateTreatment(test));
        }
        [TestMethod()]
        public void CreateTreatmetMustCallRepositoryOnce()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            service.CreateTreatment(test);
            treatmentRepo.Verify(x => x.CreateTreatment(It.IsAny<Treatment>()), Times.Once());
        }
        [TestMethod()]
        public void CreateTreatmentWithCategoryMissingException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 20, Price = 10, Category = null, IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }

        [TestMethod()]
        public void CreateTreatmentWithPriceZeroException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 20, Price = 0, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }
        [TestMethod()]
        public void CreateTreatmentWithPriceMinusException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 20, Price = -2, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }
        [TestMethod()]
        public void CreateTreatmentWithDurationZeroException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = 0, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }
        [TestMethod()]
        public void CreateTreatmentWithDurationMinusException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "has content", Duration = -2, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }
        [TestMethod()]
        public void CreateTreatmentWithDescriptionMissingException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = null, Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }
        [TestMethod()]
        public void CreateTreatmentWithDescriptionEmptyException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "has content", Description = "", Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }
        [TestMethod()]
        public void CreateTreatmentWithNameEmptyException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = "", Description = "has content", Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }
        [TestMethod()]
        public void CreateTreatmentWithNameMissingException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = new Treatment { Name = null, Description = "has content", Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateTreatment(test));
        }
        [TestMethod()]
        public void UpdateTreatmentDoesNotExistException()
        {
            var treatmentRepo = new Mock<ITreatmentRepository>();
            var helper = new Mock<IAuthenticationHelper>();
            ITreatmentApplicationService service = new TreatmentApplicationService(treatmentRepo.Object, helper.Object);
            Treatment test = null;
            treatmentRepo.Setup(x => x.GetTreatmentById(It.IsAny<int>()))
                .Returns(test);
            Treatment toUpdate = new Treatment { Id = 1, Name = "has content", Description = "has content", Duration = 20, Price = 10, Category = new Category(), IsActive = true };
            Assert.ThrowsException<NoTreatmentException>(() => service.UpdateTreatment(toUpdate));
        }




    }
}