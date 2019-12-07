using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Infrastructure.Data.Repositories
{
    public class WorkdayRepository : IWorkdayRepository
    {
        private readonly ClinicContext _dbContext;

        public WorkdayRepository(ClinicContext con)
        {
            _dbContext = con;
        }

        public Workday AddWorkday(Workday toAdd)
        {
            _dbContext.Attach(toAdd);
            _dbContext.Entry(toAdd).State = EntityState.Added;
            _dbContext.SaveChanges();
            return toAdd;
        }

        public IEnumerable<Workday> GetWorkdays()
        {
            return _dbContext.Workdays;
        }
    }
}
