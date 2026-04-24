using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public MedicineOption MedicineOption { get; set; }
        public DateTime DateTime { get; set; }

        public Order(int id, string userId, MedicineOption medicineOption,  DateTime dateTime)
        {
            Id = id;
            UserId = userId;
            MedicineOption = medicineOption;
            DateTime = dateTime;
        }
    }
}
