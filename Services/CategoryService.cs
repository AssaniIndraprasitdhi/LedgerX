using LedgerX.Data;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LedgerX.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _db;

    public CategoryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Category>> GetAllAsync(string userId, CategoryType? type = null)
    {
        var query = _db.Categories.Where(c => c.UserId == userId);
        if (type.HasValue)
            query = query.Where(c => c.Type == type.Value);
        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id, string userId)
    {
        return await _db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
    }

    public async Task<Category> CreateAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (category == null) return false;

        var hasIncomes = await _db.Incomes.AnyAsync(i => i.CategoryId == id);
        var hasExpenses = await _db.Expenses.AnyAsync(e => e.CategoryId == id);
        if (hasIncomes || hasExpenses) return false;

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task SeedDefaultCategoriesAsync(string userId)
    {
        if (await _db.Categories.AnyAsync(c => c.UserId == userId)) return;

        var defaults = new List<Category>
        {
            new() { Name = "เงินเดือน", Type = CategoryType.Income, Color = "#000000", Icon = "bi-cash-coin", UserId = userId },
            new() { Name = "ฟรีแลนซ์", Type = CategoryType.Income, Color = "#333333", Icon = "bi-laptop", UserId = userId },
            new() { Name = "ขายของ", Type = CategoryType.Income, Color = "#555555", Icon = "bi-shop", UserId = userId },
            new() { Name = "อื่นๆ", Type = CategoryType.Income, Color = "#777777", Icon = "bi-three-dots", UserId = userId },
            new() { Name = "อาหาร", Type = CategoryType.Expense, Color = "#000000", Icon = "bi-cup-hot", UserId = userId },
            new() { Name = "ค่าเดินทาง", Type = CategoryType.Expense, Color = "#222222", Icon = "bi-car-front", UserId = userId },
            new() { Name = "ค่าเช่า", Type = CategoryType.Expense, Color = "#333333", Icon = "bi-house", UserId = userId },
            new() { Name = "ค่าน้ำ-ไฟ", Type = CategoryType.Expense, Color = "#444444", Icon = "bi-lightning", UserId = userId },
            new() { Name = "ช้อปปิ้ง", Type = CategoryType.Expense, Color = "#555555", Icon = "bi-bag", UserId = userId },
            new() { Name = "สุขภาพ", Type = CategoryType.Expense, Color = "#666666", Icon = "bi-heart-pulse", UserId = userId },
            new() { Name = "หนี้", Type = CategoryType.Expense, Color = "#777777", Icon = "bi-credit-card", UserId = userId },
            new() { Name = "อื่นๆ", Type = CategoryType.Expense, Color = "#888888", Icon = "bi-three-dots", UserId = userId },
        };

        _db.Categories.AddRange(defaults);
        await _db.SaveChangesAsync();
    }
}
