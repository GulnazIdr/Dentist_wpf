using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class EmployeeUi
    {
        public int Id { get; set; }
        public String Name { get; set; }
        public String JobPosition { get; set; }
        public String Subdivision { get; set; }
        public string WorkTimeRange { get; set; }
        public string BreakTimeRange { get; set; }

        public EmployeeUi(int id, String lastname, String name, WorkTime workTime,  JobPosition jobPositioin)
        {
            Name = lastname + " " + name;
            Id = id;
            WorkTimeRange = workTime.WorkTimerRange.convertTimeRangeToString();
            BreakTimeRange = workTime.BreakTimerRange.convertTimeRangeToString();
            JobPosition = jobPositioin.Name;
            Subdivision = jobPositioin.Subdivision.Name;
        }
    }
}

