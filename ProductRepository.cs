using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class ProductRepository : IRepository<Product>
    {
        private List<Product> products = new();

        public void Add(Product item)
        {
            products.Add(item);
        }

        public List<Product> GetAll()
        {
            return products;
        }

        public Product? GetById(int id)
        {
            foreach (Product product in products)
            {
                if (product.Id == id)
                {
                    return product;
                }
            }

            return default;
        }

        public void Delete(int id)
        {
            Product? product = GetById(id);

            if (product is null)
                return;

            products.Remove(product);
        }
    }
}
