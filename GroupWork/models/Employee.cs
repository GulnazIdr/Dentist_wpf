using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cooking.Model;

namespace GroupWork.models
{
    internal class Employee
    {
        public int Id { get; set; }
        public User User { get; set; }
        public JobPosition JobPosition { get; set; }
        public WorkTime WorkTime { get; set; }
        public bool isWorkTime { get; set; }
        
        public Employee(int id,User user, WorkTime workTime, JobPosition jobPositioin) {
            Id = id;
            User = user;
            WorkTime = workTime;
            JobPosition = jobPositioin;
            isWorkTime = false;
        }
    }
}
