using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices
{
    public interface IWebpageSectionRepository
    {
        WebpageSection UpdateSection(WebpageSection toUpdate);
        WebpageSection GetSectionById(string id);
    }
}
