using BusinessObjects.Models;

namespace Repositories.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetProducts();
        Product? GetProductById(int id);
        void AddProduct(Product p);
        void UpdateProduct(Product p);
        void DeleteProduct(int id);
    }
}
