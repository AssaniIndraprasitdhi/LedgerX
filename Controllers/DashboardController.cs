using System.Security.Claims;
using LedgerX.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LedgerX.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(int? month, int? year)
    {
        var m = month ?? DateTime.Today.Month;
        var y = year ?? DateTime.Today.Year;
        var model = await _dashboardService.GetDashboardDataAsync(UserId, m, y);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetChartData(int month, int year)
    {
        var model = await _dashboardService.GetDashboardDataAsync(UserId, month, year);
        return Json(new
        {
            totalIncome = model.TotalIncome,
            totalExpense = model.TotalExpense,
            profitLoss = model.ProfitLoss,
            expenseBreakdown = model.ExpenseBreakdown,
            monthlyTrends = model.MonthlyTrends,
            budgetAlerts = model.BudgetAlerts
        });
    }
}
