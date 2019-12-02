using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class TreatmentApplicationService : ITreatmentApplicationService
    {
        private IAuthenticationHelper _authHelper;
        private ITreatmentRepository _treatRepo;
        public TreatmentApplicationService(ITreatmentRepository treatRepo, IAuthenticationHelper helper)
        {
            _authHelper = helper;
            _treatRepo = treatRepo;
        }
        /**
         * If an admin token is given the method returns all deleted treatments as well
         */
        public List<Treatment> GetTreatments(string categoryName, string adminToken)
        {
            if (!String.IsNullOrEmpty(adminToken))
            {
                if (!_authHelper.ValidateToken(TokenOption.Login, adminToken, out ValidateTokenResult result))
                {
                    throw new InvalidTokenException("Not a valid admin token");
                }
                if (result.Role != "Administrator")
                {
                    throw new InvalidTokenException("Not a valid admin token");
                }
                if (String.IsNullOrEmpty(categoryName))
                {
                    return _treatRepo.GetTreatments().ToList();
                }
                else
                {
                    return _treatRepo.GetTreatments().Where(x => x.Category.Name.ToLower() == categoryName.ToLower()).ToList();
                }
            }
            else
            {
                List<Treatment> list; 
                if (String.IsNullOrEmpty(categoryName))
                {
                    list = _treatRepo.GetTreatments().Where(x=>x.IsActive == true).ToList();
                }
                else
                {
                    list = _treatRepo.GetTreatments().Where(x => x.Category.Name.ToLower() == categoryName.ToLower() && 
                    x.IsActive == true).ToList();
                }
                //Remove sensitive information
                foreach (var treatment in list)
                {
                    treatment.Category.Treatments = null;
                }
                return list;
            }
        }
        public Treatment CreateTreatment(Treatment toAdd)
        {
            if (String.IsNullOrEmpty(toAdd.Description))
            {
                throw new InvalidContentException("A treatment must have a description");
            }
            if (String.IsNullOrEmpty(toAdd.Name))
            {
                throw new InvalidContentException("A treatment must have a name");
            }
            if (toAdd.Price <= 0)
            {
                throw new InvalidContentException("A treatment must have a price");
            }
            if (toAdd.Category == null)
            {
                throw new InvalidContentException("A treatment must have a category");
            }
            if (toAdd.Duration <= 0)
            {
                throw new InvalidContentException("A treatment must be at least have a duration time");
            }
            return _treatRepo.CreateTreatment(toAdd);
        }

        public Treatment UpdateTreatment(Treatment toUpdate)
        {

            if (String.IsNullOrEmpty(toUpdate.Description))
            {
                throw new InvalidContentException("A treatment must have a description");
            }
            if (String.IsNullOrEmpty(toUpdate.Name))
            {
                throw new InvalidContentException("A treatment must have a name");
            }
            if (toUpdate.Price <= 0)
            {
                throw new InvalidContentException("A treatment must have a price");
            }
            if (toUpdate.Category == null)
            {
                throw new InvalidContentException("A treatment must have a category");
            }
            if (toUpdate.Duration <= 0)
            {
                throw new InvalidContentException("A treatment must be at least have a duration time");
            }
            if (_treatRepo.GetTreatmentById(toUpdate.Id) == null)
            {
                throw new NoTreatmentException("The treatment does not exist");
            }
            return _treatRepo.UpdateTreatment(toUpdate);
        }
    }
}
