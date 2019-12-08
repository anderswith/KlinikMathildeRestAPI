using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Infrastructure.Data
{
    public interface IDbInitializer
    {
        void SeedDb(ClinicContext context);
    }
}
