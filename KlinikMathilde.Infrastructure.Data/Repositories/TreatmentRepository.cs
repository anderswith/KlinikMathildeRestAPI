using Microsoft.EntityFrameworkCore;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using System;
using System.Linq;
using System.Collections.Generic;
using KlinikMathilde.Core.DomainServices.Filtering;

namespace KlinikMathilde.Infrastructure.Data.Repositories
{

    public class TreatmentRepository : ITreatmentRepository
    {
        private readonly ClinicContext _dbContext;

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
            return _dbContext.Treatments.AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<Treatment> GetTreatments()
        {
            return _dbContext.Treatments.Include(x => x.Category);
        }

        public FilteredList<Treatment> GetTreatmentsAsAdmin(TreatmentFilter filter)
        {
            if (filter == null)
            {
                return new FilteredList<Treatment>()
                {
                    List = _dbContext.Treatments.Include(o => o.Category).ToList(),
                    Count = _dbContext.Treatments.Count()
                };
            }
            else
            {
                if (filter.IncludeDeleted)
                {
                    var items = _dbContext.Treatments.Include(o => o.Category)
                      .Skip((filter.CurrentPage - 1) * filter.ItemsPrPage)
                      .Take(filter.ItemsPrPage)
                      .ToList();
                    return new FilteredList<Treatment>() { List = items, Count = _dbContext.Treatments.Count() };
                }
                else
                {
                    var items = _dbContext.Treatments.Where(x => x.IsActive == true).Include(o => o.Category)
                         .Skip((filter.CurrentPage - 1) * filter.ItemsPrPage)
                         .Take(filter.ItemsPrPage)
                         .ToList();
                    return new FilteredList<Treatment>() { List = items, 
                        Count = _dbContext.Treatments.Where(x => x.IsActive == true).Count() };
                }
            }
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
