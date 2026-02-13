using LedgerX.Data;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Budget;
using Microsoft.EntityFrameworkCore;

namespace LedgerX.Services;

public class BudgetService : IBudgetService
{
    private readonly ApplicationDbContext _db;

    public BudgetService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<BudgetStatusViewModel>> GetMonthlyBudgetsAsync(string userId, int month, int year)
    {
        var budgets = await _db.Budgets
            .Include(b => b.Category)
            .Where(b => b.UserId == userId && b.Month == month && b.Year == year)
            .ToListAsync();

        var result = new List<BudgetStatusViewModel>();

        foreach (var budget in budgets)
        {
            var spent = await _db.Expenses
                .Where(e => e.UserId == userId && e.CategoryId == budget.CategoryId
                    && e.Date.Month == month && e.Date.Year == year)
                .SumAsync(e => e.Amount);

            result.Add(new BudgetStatusViewModel
            {
                Id = budget.Id,
                CategoryId = budget.CategoryId,
                CategoryName = budget.Category.Name,
                CategoryColor = budget.Category.Color,
                CategoryIcon = budget.Category.Icon,
                MonthlyLimit = budget.MonthlyLimit,
                Spent = spent
            });
        }

        return result.OrderByDescending(b => b.Percentage).ToList();
    }

    public async Task CreateOrUpdateAsync(Budget budget)
    {
        var existing = await _db.Budgets.FirstOrDefaultAsync(b =>
            b.UserId == budget.UserId && b.CategoryId == budget.CategoryId
            && b.Month == budget.Month && b.Year == budget.Year);

        if (existing != null)
        {
            existing.MonthlyLimit = budget.MonthlyLimit;
            _db.Budgets.Update(existing);
        }
        else
        {
            _db.Budgets.Add(budget);
        }

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var budget = await _db.Budgets.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        if (budget == null) return;
        _db.Budgets.Remove(budget);
        await _db.SaveChangesAsync();
    }

    public async Task<List<BudgetStatusViewModel>> GetOverBudgetAlertsAsync(string userId, int month, int year)
    {
        var all = await GetMonthlyBudgetsAsync(userId, month, year);
        return all.Where(b => b.Status != "normal").ToList();
    }
}
