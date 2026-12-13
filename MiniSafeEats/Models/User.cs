using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    internal class User
    {
        //אינטרנל בשביל שרק הוא ומי שיורש ממנו יוכלו לגשת אליו
        internal int UserId { get; set; }
        internal string Username { get; set; }
        internal string Email { get; set; }
        internal string PasswordHash { get; set; }
        internal string Role { get; set; }
    }
}
