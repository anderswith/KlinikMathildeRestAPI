using Microsoft.VisualStudio.TestTools.UnitTesting;
using KlinikMathilde.Core.ApplicationServices.Impl;
using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using Moq;

namespace KlinikMathilde.Core.ApplicationServices.Impl.Tests
{
    [TestClass()]
    public class CategoryApplicationServiceTests
    {
        [TestMethod()]
        public void GetAllCategoriesMustCallRepositoryOnce()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            service.GetCategories();
            categoryRepo.Verify(x => x.GetCategories(), Times.Once());
        }
        [TestMethod()]
        public void CreateCategoryMustCallRepositoryOnce()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category{ Name = "has content", Description = "has content", ImageUrl = "has content", IsActive = true };
            service.CreateCategory(test);
            categoryRepo.Verify(x => x.CreateCategory(It.IsAny<Category>()), Times.Once());
        }
        [TestMethod()]
        public void CreateCategoryWithNameMissingException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "", Description = "has content", ImageUrl = "has content", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateCategory(test));
        }
        [TestMethod()]
        public void CreateCategoryWithNameEmptyException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = null, Description = "has content", ImageUrl = "has content", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateCategory(test)); ;
        }
        [TestMethod()]
        public void CreateCategoryWithDescriptionEmptyException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = null, Description = "", ImageUrl = "has content", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateCategory(test)); ;
        }
        [TestMethod()]
        public void CreateCategoryWithDescriptionMissingException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "has content", Description = null, ImageUrl = "has content", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateCategory(test)); ;
        }
        [TestMethod()]
        public void CreateCategoryWithImageUrlMissingException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "has content", Description = null, ImageUrl = null, IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateCategory(test)); ;
        }
        [TestMethod()]
        public void CreateCategoryWithImageUrlEmptyException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "has content", Description = null, ImageUrl = "", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.CreateCategory(test)); ;
        }
        //test evt på .jpeg/.jpg /.png
        [TestMethod]
        public void UpdateCategoryMustCallUpdateMethodInRepositoryOnce()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category newCategory = new Category{Id = 1};
            categoryRepo.Setup(x => x.GetCategoryById(It.IsAny<int>()))
                .Returns(newCategory);
            Category test = new Category {Id = 1, Name = "has content", Description = "has content", ImageUrl = "has content", IsActive = true };
            service.UpdateCategory(test);
            categoryRepo.Verify(x => x.UpdateCategory(It.IsAny<Category>()), Times.Once());
        }
        [TestMethod()]
        public void UpdateCategoryWithNameMissingException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = null, Description = "has content", ImageUrl = "has content", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateCategory(test));
        }
        [TestMethod()]
        public void UpdateCategoryWithNameEmptyException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "", Description = "has content", ImageUrl = "has content", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateCategory(test));
        }
        [TestMethod()]
        public void UpdateCategoryWithDescriptionMissingException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "has content", Description = null, ImageUrl = "has content", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateCategory(test));
        }
        [TestMethod()]
        public void UpdateCategoryWithDescriptionEmptyException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "has content", Description = "", ImageUrl = "has content", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateCategory(test));
        }
        [TestMethod()]
        public void UpdateCategoryWithImageUrlEmptyException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "has content", Description = "has content", ImageUrl = "", IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateCategory(test));
        }
        [TestMethod()]
        public void UpdateCategoryWithImageUrlMissingException()
        {
            var categoryRepo = new Mock<ICategoryRepository>();
            ICategoryApplicationService service = new CategoryApplicationService(categoryRepo.Object);
            Category test = new Category { Name = "has content", Description = "has content", ImageUrl = null, IsActive = true };
            Assert.ThrowsException<InvalidContentException>(() => service.UpdateCategory(test));
        }


    }
}