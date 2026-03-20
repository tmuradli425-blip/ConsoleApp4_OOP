using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Order
    {
        public Customer Customer { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public double TotalPrice => Product.Price * Quantity;
        public Order(Customer customer, Product product, int quantity)
        {
            if (product.Stock < quantity)
            {
                throw new Exception("kifayet qeder stok yoxdur");
            }
            Customer = customer;
            Quantity = quantity;
            Product = product;
            product.Stock -= quantity;
        }

    }
}
