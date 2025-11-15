using BusinessObjects.Models;
using DataAccessLayer;
using Repositories.Interfaces;

namespace Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly CategoryDAO _dao = new CategoryDAO();

        public void AddCategory(Category c) => _dao.AddCategory(c);

        public void DeleteCategory(int id) => _dao.DeleteCategory(id);

        public Category? GetCategoryById(int id) => _dao.GetCategoryById(id);

        public List<Category> GetCategories() => _dao.GetCategories();

        public void UpdateCategory(Category c) => _dao.UpdateCategory(c);
    }
}
