using LedgerX.Data;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LedgerX.Services;

public class ExpenseService : IExpenseService
{
    private readonly ApplicationDbContext _db;

    public ExpenseService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Expense>> GetAllAsync(string userId, int? month = null, int? year = null, int? categoryId = null)
    {
        var query = _db.Expenses.Include(e => e.Category).Where(e => e.UserId == userId);

        if (month.HasValue && year.HasValue)
            query = query.Where(e => e.Date.Month == month.Value && e.Date.Year == year.Value);

        if (categoryId.HasValue)
            query = query.Where(e => e.CategoryId == categoryId.Value);

        return await query.OrderByDescending(e => e.Date).ThenByDescending(e => e.CreatedAt).ToListAsync();
    }

    public async Task<Expense?> GetByIdAsync(int id, string userId)
    {
        return await _db.Expenses.Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
    }

    public async Task<Expense> CreateAsync(Expense expense)
    {
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();
        return expense;
    }

    public async Task UpdateAsync(Expense expense)
    {
        _db.Expenses.Update(expense);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (expense == null) return;
        _db.Expenses.Remove(expense);
        await _db.SaveChangesAsync();
    }

    public async Task<decimal> GetMonthlyTotalAsync(string userId, int month, int year)
    {
        return await _db.Expenses
            .Where(e => e.UserId == userId && e.Date.Month == month && e.Date.Year == year)
            .SumAsync(e => e.Amount);
    }

    public async Task<Dictionary<string, decimal>> GetCategoryBreakdownAsync(string userId, int month, int year)
    {
        return await _db.Expenses
            .Include(e => e.Category)
            .Where(e => e.UserId == userId && e.Date.Month == month && e.Date.Year == year)
            .GroupBy(e => e.Category.Name)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(e => e.Amount));
    }
}
