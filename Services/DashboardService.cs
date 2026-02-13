using LedgerX.Data;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace LedgerX.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;
    private readonly IBudgetService _budgetService;

    public DashboardService(ApplicationDbContext db, IBudgetService budgetService)
    {
        _db = db;
        _budgetService = budgetService;
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync(string userId, int month, int year)
    {
        var totalIncome = await _db.Incomes
            .Where(i => i.UserId == userId && i.Date.Month == month && i.Date.Year == year)
            .SumAsync(i => i.Amount);

        var totalExpense = await _db.Expenses
            .Where(e => e.UserId == userId && e.Date.Month == month && e.Date.Year == year)
            .SumAsync(e => e.Amount);

        var expenseBreakdown = await _db.Expenses
            .Include(e => e.Category)
            .Where(e => e.UserId == userId && e.Date.Month == month && e.Date.Year == year)
            .GroupBy(e => new { e.Category.Name, e.Category.Color })
            .Select(g => new ChartDataPoint
            {
                Label = g.Key.Name,
                Value = g.Sum(e => e.Amount),
                Color = g.Key.Color
            })
            .OrderByDescending(c => c.Value)
            .ToListAsync();

        var monthlyTrends = new List<MonthlyTrend>();
        for (int i = 11; i >= 0; i--)
        {
            var targetDate = new DateTime(year, month, 1).AddMonths(-i);
            var m = targetDate.Month;
            var y = targetDate.Year;

            var income = await _db.Incomes
                .Where(inc => inc.UserId == userId && inc.Date.Month == m && inc.Date.Year == y)
                .SumAsync(inc => inc.Amount);

            var expense = await _db.Expenses
                .Where(exp => exp.UserId == userId && exp.Date.Month == m && exp.Date.Year == y)
                .SumAsync(exp => exp.Amount);

            monthlyTrends.Add(new MonthlyTrend
            {
                Label = targetDate.ToString("MMM yy"),
                Income = income,
                Expense = expense
            });
        }

        var budgetAlerts = await _budgetService.GetOverBudgetAlertsAsync(userId, month, year);

        return new DashboardViewModel
        {
            Month = month,
            Year = year,
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            ExpenseBreakdown = expenseBreakdown,
            MonthlyTrends = monthlyTrends,
            BudgetAlerts = budgetAlerts
        };
    }
}
