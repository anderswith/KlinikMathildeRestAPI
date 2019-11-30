using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.Entities;

namespace KlinikMathilde.Core.DomainServices
{
    public interface ITreatmentRepository
    {
        IEnumerable<Treatment> GetTreatments();
        Treatment CreateTreatment(Treatment toAdd);
        Treatment UpdateTreatment(Treatment toUpdate);
        Treatment GetTreatmentById(int id);
    }
}
