using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.Entities;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public interface ICategoryApplicationService
    {
        List<Category> GetCategories();
        Category CreateCategory(Category toAdd);
        Category UpdateCategory(Category toUpdate);
        Category DeleteCategory(int id);
    }
}
