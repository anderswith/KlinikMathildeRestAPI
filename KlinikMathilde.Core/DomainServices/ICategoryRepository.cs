using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices
{
    public interface ICategoryRepository
    {
        Category CreateCategory(Category toAdd);
        IEnumerable<Category> GetCategories();
        Category UpdateCategory(Category toUpdate);
        Category GetCategoryById(int id);
        Category DeleteCategory(int id);
    }
}
