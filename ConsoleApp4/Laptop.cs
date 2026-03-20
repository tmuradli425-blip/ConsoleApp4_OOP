using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Laptop : Product
    {
        public int Ram { get; set; }
        public string Processor { get; set; }
        public Laptop(string name, double price, int stock, int ram, string processor) : base(name, price, stock)
        {
            Ram = ram;
            Processor = processor;
        }
    }
}
