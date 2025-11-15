using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    public class ProductDAO
    {
        public List<Product> GetProducts()
        {
            using var context = new MyStoreContext();
            return context.Products.Include(p => p.Category).AsNoTracking().ToList();
        }

        public Product? GetProductById(int id)
        {
            using var context = new MyStoreContext();
            return context.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
        }

        public void AddProduct(Product product)
        {
            using var context = new MyStoreContext();
            context.Products.Add(product);
            context.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            using var context = new MyStoreContext();
            context.Products.Update(product);
            context.SaveChanges();
        }

        public void DeleteProduct(int id)
        {
            using var context = new MyStoreContext();
            var item = context.Products.Find(id);
            if (item != null) { context.Products.Remove(item); context.SaveChanges(); }
        }
    }
}
