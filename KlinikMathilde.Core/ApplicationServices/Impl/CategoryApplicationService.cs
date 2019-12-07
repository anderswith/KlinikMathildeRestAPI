using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class CategoryApplicationService : ICategoryApplicationService
    {
        private readonly ICategoryRepository _categoryRepo;
        public CategoryApplicationService(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }
        public Category CreateCategory(Category toAdd)
        {
            if (string.IsNullOrEmpty(toAdd.Name))
            {
                throw new InvalidContentException("A category must have a name");
            }

            if (string.IsNullOrEmpty(toAdd.Description))
            {
                throw new InvalidContentException("A category must have a description");
            }
            if (string.IsNullOrEmpty(toAdd.ImageUrl))
            {
                throw new InvalidContentException("A category must have a ImageUrl");
            }
            return _categoryRepo.CreateCategory(toAdd);
        }

        public Category DeleteCategory(int id)
        {
            if (_categoryRepo.GetCategoryById(id) == null)
            {
                throw new NoCategoryException("No category with given ID");
            }
            return _categoryRepo.DeleteCategory(id);
        }

        public List<Category> GetCategories()
        {
            return _categoryRepo.GetCategories().ToList();
        }

        public Category UpdateCategory(Category toUpdate)
        {
            if (string.IsNullOrEmpty(toUpdate.Name))
            {
                throw new InvalidContentException("A category must have a name");
            }
            if (string.IsNullOrEmpty(toUpdate.Description))
            {
                throw new InvalidContentException("A category must have a description");
            }
            if (string.IsNullOrEmpty(toUpdate.ImageUrl))
            {
                throw new InvalidContentException("A category must have a imageUrl");
            }
            if (_categoryRepo.GetCategoryById(toUpdate.Id) == null)
            {
                throw new NoCategoryException("The category does not exist");
            }
            return _categoryRepo.UpdateCategory(toUpdate);
        }
    }
}
