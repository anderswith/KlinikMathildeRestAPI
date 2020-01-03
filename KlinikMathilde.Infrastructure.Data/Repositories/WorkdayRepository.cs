using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public Workday DeleteWorkday(int id)
        {
            //// Delete all related workbreaks
            //var breakList = _dbContext.WorkBreaks.Where(x => x.Workday.Id == id);
            //foreach (var workBreak in breakList)
            //{
            //    _dbContext.Entry(workBreak).State = EntityState.Deleted;
            //}
            // Delete the actual workday
            var workday = _dbContext.Attach(new Workday { Id = id }).Entity;
            _dbContext.Entry(workday).State = EntityState.Deleted;
            _dbContext.SaveChanges();
            return workday;
        }

        public Workday GetWorkdayById(int id)
        {
            return _dbContext.Workdays.Where(x => x.Id == id).AsNoTracking().FirstOrDefault();
        }

        public IEnumerable<Workday> GetWorkdays()
        {
            return _dbContext.Workdays;
        }
    }
}
