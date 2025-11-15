using BusinessObjects.Models;

namespace Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        List<Category> GetCategories();
        Category? GetCategoryById(int id);
        void AddCategory(Category c);
        void UpdateCategory(Category c);
        void DeleteCategory(int id);
    }
}
