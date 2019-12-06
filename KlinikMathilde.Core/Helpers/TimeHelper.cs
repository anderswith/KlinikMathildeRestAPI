using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Core.Helpers
{
    public class TimeHelper : ITimeHelper
    {
        public DateTime GetCurrentTimeInDanishTime()
        {
            var now = DateTime.Now.ToUniversalTime();
            var denmarkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            var danishTimeNow = TimeZoneInfo.ConvertTimeFromUtc(now, denmarkTimeZone);
            return danishTimeNow;
        }
    }
}
