using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class VisitorApplicationService : IVisitorApplicationService
    {
        private readonly IEmailService _service;

        public VisitorApplicationService(IEmailService service)
        {
            _service = service;
        }
        public void SendMessageFromVisitor(MessageModel message)
        {
            if(string.IsNullOrEmpty(message.Name))
            {
                throw new NoNameException("Beskeden skal indeholde et navn");
            }
            if(string.IsNullOrEmpty(message.Message))
            {
                throw new InvalidContentException("Beskeden må ikke være tom");
            }
            _service.SendMessageFromVisitor(message);
        }
    }
}
