using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class JobPosition
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Subdivision Subdivision { get; set; }
        public JobPosition(int id, string name, Subdivision subdivision)
        {
            Id = id;
            Name = name;
            Subdivision = subdivision;
        }
    }
}
