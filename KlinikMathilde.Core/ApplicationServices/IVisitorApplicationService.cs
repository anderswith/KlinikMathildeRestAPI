using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.ApplicationServices
{
    public interface IVisitorApplicationService
    {
        void SendMessageFromVisitor(MessageModel message);
    }
}
