using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Admin : User
    {

        public string Role { get; set; }
        public Admin(string name, string email, string role) : base(name, email)
        {
            Role = Role;
        }
    }
}
