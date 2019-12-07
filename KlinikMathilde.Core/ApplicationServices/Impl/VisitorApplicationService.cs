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
                throw new NoNameException("The message must include a name");
            }
            if(string.IsNullOrEmpty(message.Message))
            {
                throw new InvalidContentException("The message can't be null or empty");
            }
            _service.SendMessageFromVisitor(message);
        }
    }
}
