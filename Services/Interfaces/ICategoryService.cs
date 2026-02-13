using LedgerX.Models;

namespace LedgerX.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync(string userId, CategoryType? type = null);
    Task<Category?> GetByIdAsync(int id, string userId);
    Task<Category> CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task<bool> DeleteAsync(int id, string userId);
    Task SeedDefaultCategoriesAsync(string userId);
}
