using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Product
    {
        public string Name { get; set; }
        private double price;
        private int stock;
        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0) price = value;
                else throw new Exception("Sifir olmamalidir");

            }
        }
        public int Stock
        {
            get { return stock; }
            set
            {
                if (value > 0) stock = value;
                else throw new Exception("Sifir ola bilmez");
            }
        }
        public Product(string name, double price, int stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
        }
    }
}