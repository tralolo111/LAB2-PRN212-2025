using BusinessObjects.Models;
using Repositories.Implementations;
using Services.Interfaces;

namespace Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ProductRepository _repo = new ProductRepository();

        public void AddProduct(Product p) => _repo.AddProduct(p);

        public void DeleteProduct(int id) => _repo.DeleteProduct(id);

        public Product? GetProductById(int id) => _repo.GetProductById(id);

        public List<Product> GetProducts() => _repo.GetProducts();

        public void UpdateProduct(Product p) => _repo.UpdateProduct(p);
    }
}
