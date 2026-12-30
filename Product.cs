using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class Product : IComparable<Product>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public Product()
        {
        }

        public Product(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        public int CompareTo(Product? other)
        {
            if (other is null || Price > other.Price)
                return 1;
            else if (Price < other.Price)
                return -1;
            else
                return 0;
        }

        public override string ToString()
        {
            return $"{Id} - {Name} - {Price} EGP";
        }
    }
}
