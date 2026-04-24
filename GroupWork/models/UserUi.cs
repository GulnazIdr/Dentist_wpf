using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class UserUi
    {
        public int? Id { get; set; }
        public string? LastName { get; set; }
        public string? Name { get; set; }
        public string Login { get; set; }
        public string? Phone { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
        public UserUi(string login, string pswd, string? lastName = null, string? name = null, string? phone = null)
        {
            LastName = lastName;
            Name = name;
            Login = login;
            Phone = phone;
            Password = pswd;

            Role role = Role.Client;
            switch (login)
            {
                case "admin":
                    if (pswd == "123") role = Role.Admin;
                    break;
                case "empl":
                    if (pswd == "456") role = Role.Employee;
                    break;
                default:
                    break;
            }
            Role = role;
        }
    }
}
