using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices
{
    public interface IWorkdayRepository
    {
        Workday AddWorkday(Workday toAdd);
        IEnumerable<Workday> GetWorkdays();

        Workday GetWorkdayById(int id);
        Workday DeleteWorkday(int id);
    }
}
