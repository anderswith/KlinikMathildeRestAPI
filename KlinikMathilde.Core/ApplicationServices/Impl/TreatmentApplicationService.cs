using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.DomainServices.Filtering;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class TreatmentApplicationService : ITreatmentApplicationService
    {
        private readonly ITreatmentRepository _treatRepo;
        public TreatmentApplicationService(ITreatmentRepository treatRepo)
        {
            _treatRepo = treatRepo;
        }

        public List<Treatment> GetTreatments(string categoryName)
        {
            List<Treatment> list;
            if (string.IsNullOrEmpty(categoryName))
            {
                list = _treatRepo.GetTreatments().Where(x => x.IsActive == true).ToList();
            }
            else
            {
                list = _treatRepo.GetTreatments().Where(x => x.Category != null && string.Equals(x.Category.Name, categoryName, StringComparison.CurrentCultureIgnoreCase) &&
                x.IsActive == true).ToList();
            }
            //Remove sensitive information
            foreach (var treatment in list)
            {
                treatment.Category.Treatments = null;
            }
            return list;
        }

        public FilteredList<Treatment> GetTreatmentsAsAdmin(TreatmentFilter filter)
        {
            if (filter.ItemsPrPage == 0 || filter.CurrentPage == 0)
            {
                return _treatRepo.GetTreatmentsAsAdmin(null);
            }
            return _treatRepo.GetTreatmentsAsAdmin(filter);

        }

        public Treatment CreateTreatment(Treatment toAdd)
        {
            if (string.IsNullOrEmpty(toAdd.Description))
            {
                throw new InvalidContentException("En behandling skal have en beskrivelse");
            }
            if (string.IsNullOrEmpty(toAdd.Name))
            {
                throw new InvalidContentException("En behandling skal have et navn");
            }
            if (toAdd.Price <= 0)
            {
                throw new InvalidContentException("En behandling skal have en pris");
            }
            if (toAdd.Category == null)
            {
                throw new InvalidContentException("En behandling skal have en kategori");
            }
            if (toAdd.Duration <= 0)
            {
                throw new InvalidContentException("En behandling skal have en varighed");
            }
            return _treatRepo.CreateTreatment(toAdd);
        }

        public Treatment UpdateTreatment(Treatment toUpdate)
        {
            if (string.IsNullOrEmpty(toUpdate.Description))
            {
                throw new InvalidContentException("En behandling skal have en beskrivelse");
            }
            if (string.IsNullOrEmpty(toUpdate.Name))
            {
                throw new InvalidContentException("En behandling skal have et navn");
            }
            if (toUpdate.Price <= 0)
            {
                throw new InvalidContentException("En behandling skal have en pris");
            }
            if (toUpdate.Category == null)
            {
                throw new InvalidContentException("En behandling skal have en kategori");
            }
            if (toUpdate.Duration <= 0)
            {
                throw new InvalidContentException("En behandling skal have en varighed");
            }
            if (_treatRepo.GetTreatmentById(toUpdate.Id) == null)
            {
                throw new NoTreatmentException("Ingen behandling med det pågældende id");
            }
            return _treatRepo.UpdateTreatment(toUpdate);
        }
    }
}
