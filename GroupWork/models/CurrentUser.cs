using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GroupWork.models;

namespace Cooking.Model
{
    internal class CurrentUser
    {
        public static User? currentUser { get; set; } = null;
    }
}