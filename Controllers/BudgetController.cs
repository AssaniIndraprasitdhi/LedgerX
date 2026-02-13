using System.Security.Claims;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Budget;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LedgerX.Controllers;

[Authorize]
public class BudgetController : Controller
{
    private readonly IBudgetService _budgetService;
    private readonly ICategoryService _categoryService;

    public BudgetController(IBudgetService budgetService, ICategoryService categoryService)
    {
        _budgetService = budgetService;
        _categoryService = categoryService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(int? month, int? year)
    {
        var m = month ?? DateTime.Today.Month;
        var y = year ?? DateTime.Today.Year;
        var budgets = await _budgetService.GetMonthlyBudgetsAsync(UserId, m, y);
        var categories = await _categoryService.GetAllAsync(UserId, CategoryType.Expense);

        ViewBag.Categories = categories;
        ViewBag.Month = m;
        ViewBag.Year = y;
        return View(budgets);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrUpdate(BudgetFormViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var budget = new Budget
        {
            CategoryId = model.CategoryId,
            MonthlyLimit = model.MonthlyLimit,
            Month = model.Month,
            Year = model.Year,
            UserId = UserId
        };

        await _budgetService.CreateOrUpdateAsync(budget);
        TempData["Success"] = "บันทึกงบประมาณเรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _budgetService.DeleteAsync(id, UserId);
        TempData["Success"] = "ลบงบประมาณเรียบร้อยแล้ว";
        return Ok();
    }
}
