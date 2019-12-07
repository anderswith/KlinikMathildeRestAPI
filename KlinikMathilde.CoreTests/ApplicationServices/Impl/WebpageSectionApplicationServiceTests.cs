using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace KlinikMathilde.CoreTests.ApplicationServices.Impl
{
    [TestClass()]
    public class WebpageSectionApplicationServiceTests
    {

        [TestMethod()]
        public void NoSectionExceptionOnUpdate()
        {
            var webSectionRepo = new Mock<IWebpageSectionRepository>();
            IWebpageSectionApplicationService service = new WebpageSectionApplicationService(webSectionRepo.Object);
            WebpageSection test = new WebpageSection { Section = "", Content = "Content here" };
            Assert.ThrowsException<InvalidSectionException>(() => service.UpdateWebSection(test));
        }
        [TestMethod()]
        public void MustCallRepositoryOnceTestDuringUpdate()
        {
            var webSectionRepo = new Mock<IWebpageSectionRepository>();
            IWebpageSectionApplicationService service = new WebpageSectionApplicationService(webSectionRepo.Object);
            WebpageSection test = new WebpageSection { Section = "section", Content = "Content here" };
            
            webSectionRepo.Setup(x => x.GetSectionById(It.IsAny<string>()))
                .Returns(new WebpageSection{Section="section",Content="content"});
            service.UpdateWebSection(test);
            webSectionRepo.Verify(x => x.GetSectionById(It.IsAny<string>()), Times.Once);
        }
        [TestMethod()]
        public void SectionMustBeAValidSectionInDb()
        {
            //null value
            WebpageSection testObject = null;
            var webSectionRepo = new Mock<IWebpageSectionRepository>();
            IWebpageSectionApplicationService service = new WebpageSectionApplicationService(webSectionRepo.Object);
            WebpageSection test = new WebpageSection { Section = "section", Content = "Content here" };
            webSectionRepo.Setup(x => x.GetSectionById(It.IsAny<string>()))
                .Returns(testObject);
            Assert.ThrowsException<InvalidSectionException>(() => service.UpdateWebSection(test));
        }
        [TestMethod()]
        public void NoSectionFoundException()
        {
            //null value
            WebpageSection testObject = null;
            var webSectionRepo = new Mock<IWebpageSectionRepository>();
            IWebpageSectionApplicationService service = new WebpageSectionApplicationService(webSectionRepo.Object);
            webSectionRepo.Setup(x => x.GetSectionById(It.IsAny<string>()))
                .Returns(testObject);
            Assert.ThrowsException<NoWebSectionException>(() => service.GetWebpageSection("test"));
        }

    }
}