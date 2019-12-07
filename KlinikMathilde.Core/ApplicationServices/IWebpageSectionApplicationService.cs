using KlinikMathilde.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices
{
    public interface IWebpageSectionApplicationService
    {
        WebpageSection UpdateWebSection(WebpageSection toUpdate);
        WebpageSection GetWebpageSection(string section);
    }
}
