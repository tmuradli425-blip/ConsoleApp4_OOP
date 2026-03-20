using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Customer : User
    {
        private double cariBalans;
        public double Balance
        {
            get => cariBalans;
            set
            {
                if (value < 0)
                    throw new Exception("Balans menfi ola bilmez.");
                cariBalans = value;
            }
        }
        public Customer(string name, string email, double balance) : base(name, email)
        {
            Balance = balance;
        }
    }
}

