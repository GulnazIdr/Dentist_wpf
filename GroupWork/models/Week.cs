using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class Week
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Week(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
