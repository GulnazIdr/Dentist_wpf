using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class Subdivision
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Subdivision(int id , string name)
        {
            Id = id;
            Name = name;
        } 
    }
}
