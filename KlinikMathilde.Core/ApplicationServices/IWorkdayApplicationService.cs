using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices
{
    public interface IWorkdayApplicationService
    {
        Workday AddWorkday(Workday toAdd);
        List<Workday> AddWorkdayRange(List<Workday> toAdd);
        Workday UpdateWorkday(Workday toUpdate);
        Workday DeleteWorkday(int id);
    }
}
