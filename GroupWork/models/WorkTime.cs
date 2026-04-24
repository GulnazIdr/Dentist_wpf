using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GroupWork.domain;

namespace GroupWork.models
{
    internal class WorkTime
    {
        public int Id { get; set; }
        public String StartWeek { get; set; }
        public String EndWeek { get; set; }
        public TimeRange WorkTimerRange { get; set;  }
        public TimeRange BreakTimerRange { get; set; }
        public WorkTime(int id, String startWeek, String endWeek, TimeRange workTimeRange, TimeRange breakTimeRange)
        {
            Id = id;
            StartWeek =startWeek;
            EndWeek = endWeek;
            WorkTimerRange = workTimeRange;
            BreakTimerRange = breakTimeRange;
        }
    }
}
