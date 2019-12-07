using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KlinikMathilde.Infrastructure.Data.Repositories
{
    public class WebpageSectionRepository : IWebpageSectionRepository
    {
        private readonly ClinicContext _dbContext;

        public WebpageSectionRepository(ClinicContext con)
        {
            _dbContext = con;
        }

        public WebpageSection GetSectionById(string id)
        {
            return _dbContext.WebpageSections.FirstOrDefault((webSection) => webSection.Section == id);
        }

        public WebpageSection UpdateSection(WebpageSection toUpdate)
        {
            var entries = _dbContext.ChangeTracker.Entries().ToList();
            foreach (var entry in entries)
            {
                entry.State = EntityState.Detached;
            }
            _dbContext.Attach(toUpdate).State = EntityState.Modified;
            _dbContext.SaveChanges();
            return toUpdate;
        }
    }
}
