using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class User
    {
        public string Name { get; set; }
        private string email { get; set; }
        public string Email
        {
            get { return email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Email cannot be empty.");
                email = value;
            }
        }
        public User(string name, string email)
        {
           Name = name;
           Email = email;
        }
    }
}

