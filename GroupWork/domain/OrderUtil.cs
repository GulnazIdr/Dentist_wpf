using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GroupWork.db_service;
using GroupWork.models;

namespace GroupWork.domain
{
    internal class OrderUtil
    {
        public static OrderUi convertToOrderUi(Order order)
        {
            UserDb userDb = new UserDb();
            User? user = userDb.LoadUser(order.UserId);
            
            return new OrderUi(
                order.Id, user, order.MedicineOption.Option, order.DateTime
                );
        }
    }
}
