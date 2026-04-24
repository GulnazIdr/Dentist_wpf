using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupWork.models
{
    internal class User
    {
        public string? LastName { get; set; }
        public string? Name { get; set; }
        public string Login { get; set; }
        public string? Phone { get; set; }
        public string Password { get; set; }
        public int? RoleId { get; set; }
        public User(string login, string pswd, int? role = null, string? lastName = null, string? name = null, string? phone = null) {
            LastName = lastName;
            Name = name;
            Login = login;
            Phone = phone;
            Password = pswd;
            RoleId = role;
        }
    }
}
