using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.DomainServices.Filtering;
using KlinikMathilde.Core.Entities;

namespace KlinikMathilde.Core.DomainServices
{
    public interface ITreatmentRepository
    {
        IEnumerable<Treatment> GetTreatments();
        FilteredList<Treatment> GetTreatmentsAsAdmin(TreatmentFilter filter);
        Treatment CreateTreatment(Treatment toAdd);
        Treatment UpdateTreatment(Treatment toUpdate);
        Treatment GetTreatmentById(int id);
    }
}
