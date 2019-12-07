using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KlinikMathilde.Infrastructure.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ClinicContext _dbContext;

        public CategoryRepository(ClinicContext con)
        {
            _dbContext = con;
        }
        public Category CreateCategory(Category toAdd)
        {
            var addedCategory = _dbContext.Categories.Add(toAdd).Entity;
            _dbContext.SaveChanges();
            return addedCategory;
        }

        public Category DeleteCategory(int id)
        {
            var entity = _dbContext.Categories.Remove(new Category { Id = id }).Entity;
            _dbContext.SaveChanges();
            return entity;
        }

        public IEnumerable<Category> GetCategories()
        {
            return _dbContext.Categories;
        }

        public Category GetCategoryById(int id)
        {
            return _dbContext.Categories.AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        public Category UpdateCategory(Category toUpdate)
        {
            _dbContext.Attach(toUpdate);
            _dbContext.Entry(toUpdate).State = EntityState.Modified;
            _dbContext.SaveChanges();
            return toUpdate;
        }
    }
}
