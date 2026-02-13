using LedgerX.Data;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LedgerX.Services;

public class IncomeService : IIncomeService
{
    private readonly ApplicationDbContext _db;

    public IncomeService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Income>> GetAllAsync(string userId, int? month = null, int? year = null, int? categoryId = null)
    {
        var query = _db.Incomes.Include(i => i.Category).Where(i => i.UserId == userId);

        if (month.HasValue && year.HasValue)
            query = query.Where(i => i.Date.Month == month.Value && i.Date.Year == year.Value);

        if (categoryId.HasValue)
            query = query.Where(i => i.CategoryId == categoryId.Value);

        return await query.OrderByDescending(i => i.Date).ThenByDescending(i => i.CreatedAt).ToListAsync();
    }

    public async Task<Income?> GetByIdAsync(int id, string userId)
    {
        return await _db.Incomes.Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
    }

    public async Task<Income> CreateAsync(Income income)
    {
        _db.Incomes.Add(income);
        await _db.SaveChangesAsync();
        return income;
    }

    public async Task UpdateAsync(Income income)
    {
        _db.Incomes.Update(income);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var income = await _db.Incomes.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
        if (income == null) return;
        _db.Incomes.Remove(income);
        await _db.SaveChangesAsync();
    }

    public async Task<decimal> GetMonthlyTotalAsync(string userId, int month, int year)
    {
        return await _db.Incomes
            .Where(i => i.UserId == userId && i.Date.Month == month && i.Date.Year == year)
            .SumAsync(i => i.Amount);
    }
}
