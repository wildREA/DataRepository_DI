using Microsoft.Extensions.DependencyInjection;

namespace DataRepository_DI
{
    public interface IProductRepository
    {
        List<string> GetAllProducts();  // Returns all products stored in memory from InMemoryProductRepository
        void AddProduct(string product);
    }

    internal class ProductRepository
    {
        static void Main(string[] args)
        {
            IProductRepository productRepository = new InMemoryProductRepository();
            ProductService productService = new ProductService(productRepository);

            productService.AddProduct("Sample Product #1");
            productService.AddProduct("Sample Product #2");
            productService.AddProduct("Sample Product #3");

            List<string> products = productRepository.GetAllProducts();
            Console.WriteLine("Products in the repository:");
            foreach (var _object in products)
            {
                Console.WriteLine(_object);
            }
        }
    }
}
