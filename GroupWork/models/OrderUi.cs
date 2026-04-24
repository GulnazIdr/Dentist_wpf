using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class OrderUi
    {
        public int Id { get; set; }
        public User User { get; set; }
        public String MedicineOption { get; set; }
        public DateTime DateTime { get; set; }

        public OrderUi(int id, User user, String medicineOption,  DateTime dateTime)
        {
            Id = id;
            User = user;
            MedicineOption = medicineOption;
            DateTime = dateTime;
        }
    }
}
