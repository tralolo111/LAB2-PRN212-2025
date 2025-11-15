using BusinessObjects.Models;

namespace Services.Interfaces
{
    public interface IProductService
    {
        List<Product> GetProducts();
        Product? GetProductById(int id);
        void AddProduct(Product p);
        void UpdateProduct(Product p);
        void DeleteProduct(int id);
    }
}
