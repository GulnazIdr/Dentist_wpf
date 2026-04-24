using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GroupWork.models;

namespace GroupWork.domain
{
    public class TimeUtil
    {
        public static TimeRange convertStringToTimeRange(int timeRangeId, String timeString)
        {
            string[] times = timeString.Split("-");
            TimeRange timeRange = new TimeRange(timeRangeId, TimeOnly.Parse(times[0]), TimeOnly.Parse(times[1]));
            return timeRange;
        }
    }
}
