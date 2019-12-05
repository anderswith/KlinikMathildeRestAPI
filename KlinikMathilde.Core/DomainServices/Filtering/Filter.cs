using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.DomainServices.Filtering
{
    public class UserFilter
    {
        public int CurrentPage { get; set; }
        public int ItemsPrPage { get; set; }
        public string SearchWord { get; set; }

    }
}
