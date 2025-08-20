using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataRepository_DI
{
    internal class InMemoryProductRepository : IProductRepository
    {
        private readonly List<string> _products;

        // List of products stored in memory
        public InMemoryProductRepository()
        {
            _products = new List<string>();
        }

        // Returns all products stored in memory
        public List<string> GetAllProducts()
        {
            return _products;
        }

        // Adds a product to the in-memory list
        public void AddProduct(string product)
        {
            _products.Add(product);
        }
    }
}
