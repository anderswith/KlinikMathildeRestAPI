using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Entities;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class WebpageSectionApplicationService : IWebpageSectionApplicationService
    {
        private readonly IWebpageSectionRepository _rep;

        public WebpageSectionApplicationService(IWebpageSectionRepository rep)
        {
            _rep = rep;
        }
        public WebpageSection GetWebpageSection(string section)
        {
            var foundSection = _rep.GetSectionById(section);
            if(foundSection==null)
            {
                throw new NoWebSectionException("No webpage section with the given id");
            }
            return foundSection;
        }
        public WebpageSection UpdateWebsection(WebpageSection toUpdate)
        {
            if (toUpdate.Section == null || toUpdate.Section == "")
            {
                throw new InvalidSectionException("Section can't be null or empty");
            }
            if (_rep.GetSectionById(toUpdate.Section) == null)
            {
                throw new InvalidSectionException("Section key isn't valid");
            }
            return _rep.UpdateSection(toUpdate);
        }
    }
}
