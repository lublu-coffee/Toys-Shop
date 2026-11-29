using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToysShopApp
{
    public static class AuthUser
    {
        public static string UserName { get; set; }
        public static string Role { get; set; }
        public static bool IsAuth { get; set; }

        public static void Login(string name, string role)
        {
            UserName = name;
            Role = role;
            IsAuth = true;
        }
        public static void Logout()
        {
            UserName = null;
            Role = null;
            IsAuth = false;
        }
    }
}
