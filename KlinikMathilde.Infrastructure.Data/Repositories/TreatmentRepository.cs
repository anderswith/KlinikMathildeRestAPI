using Microsoft.EntityFrameworkCore;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using System;
using System.Linq;
using System.Collections.Generic;

namespace KlinikMathilde.Infrastructure.Data.Repositories
{
    
    public class TreatmentRepository : ITreatmentRepository
    {
        private ClinicContext _dbContext;

        public TreatmentRepository(ClinicContext con)
        {
            _dbContext = con;
        }

        public Treatment CreateTreatment(Treatment toAdd)
        {
            _dbContext.Treatments.Attach(toAdd);
            _dbContext.Entry(toAdd).State = EntityState.Added;
            _dbContext.SaveChanges();
            return toAdd;
        }



        public Treatment GetTreatmentById(int id)
        {
            return _dbContext.Treatments.AsNoTracking().FirstOrDefault(x => x.TreatmentId == id);
        }

        public IEnumerable<Treatment> GetTreatments()
        {
            return _dbContext.Treatments.Include(x => x.Category);
        }

        public Treatment UpdateTreatment(Treatment toUpdate)
        {
            _dbContext.Attach(toUpdate);
            _dbContext.Entry(toUpdate).State = EntityState.Modified;
            _dbContext.Entry(toUpdate).Reference(x => x.Category).IsModified = true;
            _dbContext.SaveChanges();
            return toUpdate;
        }
    }
}
