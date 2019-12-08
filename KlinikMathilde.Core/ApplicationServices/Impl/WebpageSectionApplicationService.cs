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
            if (foundSection == null)
            {
                throw new NoWebSectionException("Ingen webpage sektion med det pågældende id");
            }
            return foundSection;
        }
        public WebpageSection UpdateWebSection(WebpageSection toUpdate)
        {
            if (string.IsNullOrEmpty(toUpdate.Section))
            {
                throw new InvalidSectionException("En sektion må ikke være tom");
            }
            if (_rep.GetSectionById(toUpdate.Section) == null)
            {
                throw new InvalidSectionException("Sektionsnøglen er ugyldig");
            }
            return _rep.UpdateSection(toUpdate);
        }
    }
}
