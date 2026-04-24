using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GroupWork.models;

namespace GroupWork.domain
{
    internal class EmployeeUtil
    {
        public static EmployeeUi convertToEmployeeUi(Employee employee)
        {
            return new EmployeeUi(
                employee.Id, employee.User.LastName, employee.User.Name, employee.WorkTime, employee.JobPosition
                );
        }
    }
}
