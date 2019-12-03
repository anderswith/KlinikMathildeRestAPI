using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices
{
    public interface ITreatmentApplicationService
    {
        List<Treatment> GetTreatments(string categoryName);
        Treatment CreateTreatment(Treatment toAdd);
        Treatment UpdateTreatment(Treatment toUpdate);

        List<Treatment> GetTreatmentsAsAdmin(string categoryName);
    }
}
