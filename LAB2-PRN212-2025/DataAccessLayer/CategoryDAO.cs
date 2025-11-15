using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    public class CategoryDAO
    {
        public List<Category> GetCategories()
        {
            using var context = new MyStoreContext();
            return context.Categories.AsNoTracking().ToList();
        }

        public Category? GetCategoryById(int id)
        {
            using var context = new MyStoreContext();
            return context.Categories.Find(id);
        }

        public void AddCategory(Category category)
        {
            using var context = new MyStoreContext();
            context.Categories.Add(category);
            context.SaveChanges();
        }

        public void UpdateCategory(Category category)
        {
            using var context = new MyStoreContext();
            context.Categories.Update(category);
            context.SaveChanges();
        }

        public void DeleteCategory(int id)
        {
            using var context = new MyStoreContext();
            var item = context.Categories.Find(id);
            if (item != null) { context.Categories.Remove(item); context.SaveChanges(); }
        }
    }
}
