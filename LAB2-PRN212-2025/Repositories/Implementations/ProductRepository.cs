using BusinessObjects.Models;
using DataAccessLayer;
using Repositories.Interfaces;

namespace Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDAO _dao = new ProductDAO();

        public void AddProduct(Product p) => _dao.AddProduct(p);

        public void DeleteProduct(int id) => _dao.DeleteProduct(id);

        public Product? GetProductById(int id) => _dao.GetProductById(id);

        public List<Product> GetProducts() => _dao.GetProducts();

        public void UpdateProduct(Product p) => _dao.UpdateProduct(p);
    }
}
