using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Phone : Product
    {
public string Brand { get; set; }
        public string Storage { get; set; }
        public Phone(string name, double price, int stock, string brand, string storage) : base(name, price, stock)
        {
            Brand = brand;
            Storage = storage;
        }
    }
}
