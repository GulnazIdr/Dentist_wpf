using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class Task
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Employee Employee { get; set; }
        public Order Order{ get; set; }
        public Task(int id, string name, Employee employee, Order order)
        {
            Id = id;
            Name = name;
            Employee = employee;
            Order = order;
        }
    }
}
