using ECommerce.Domain.Models;

namespace ECommerce.Application.Repositories.Interfaces {
    public interface ICategoryRepository {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<int?> GetCategoryIdByNameAsync(string categoryName);
        Task AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);
    }
}
