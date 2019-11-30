using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;
using KlinikMathilde.Core.Helpers;

namespace KlinikMathilde.Core.ApplicationServices.Impl
{
    public class VisitorApplicationService : IVisitorApplicationService
    {
        private IEmailApplicationService _service;

        public VisitorApplicationService(IEmailApplicationService service)
        {
            _service = service;
        }
        public void SendMessageFromVisitor(MessageModel message)
        {
            if(message.Name == null || message.Name == "")
            {
                throw new NoNameException("The message must include a name");
            }
            if(message.Message == null || message.Message == "")
            {
                throw new InvalidContentException("The message can't be null or empty");
            }
            _service.SendMessageFromVisitor(message);
        }
    }
}
