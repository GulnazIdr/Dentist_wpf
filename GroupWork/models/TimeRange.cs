using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    public class TimeRange
    {
        public int Id { get; set; }
        public TimeOnly TimeStart { get; set; }
        public TimeOnly TimeEnd { get; set; }

        public TimeRange(int id, TimeOnly timeStart, TimeOnly timeEnd)
        {
            Id = id;
            TimeStart = timeStart;
            TimeEnd = timeEnd;
        }

        public  string convertTimeRangeToString()
        {
            return this.TimeStart + "-" + this.TimeEnd;   
        }

        
    }
}
