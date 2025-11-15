using BusinessObjects.Models;
using Repositories.Implementations;
using Services.Interfaces;

namespace Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly CategoryRepository _repo = new CategoryRepository();

        public List<Category> GetCategories() => _repo.GetCategories();
    }
}
