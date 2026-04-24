using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class MedicineOption
    {
        public int Id { get; set; }
        public string Option { get; set; }

        public MedicineOption (int id, string option)
        {
            Id = id;
            Option = option;
        }
    }
}
