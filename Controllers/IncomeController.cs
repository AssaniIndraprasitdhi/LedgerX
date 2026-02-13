using System.Security.Claims;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Income;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LedgerX.Controllers;

[Authorize]
public class IncomeController : Controller
{
    private readonly IIncomeService _incomeService;
    private readonly ICategoryService _categoryService;

    public IncomeController(IIncomeService incomeService, ICategoryService categoryService)
    {
        _incomeService = incomeService;
        _categoryService = categoryService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(int? month, int? year, int? categoryId)
    {
        var m = month ?? DateTime.Today.Month;
        var y = year ?? DateTime.Today.Year;
        var items = await _incomeService.GetAllAsync(UserId, m, y, categoryId);
        var categories = await _categoryService.GetAllAsync(UserId, CategoryType.Income);

        ViewBag.Categories = categories;
        ViewBag.Month = m;
        ViewBag.Year = y;
        ViewBag.CategoryId = categoryId;
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _incomeService.GetByIdAsync(id, UserId);
        if (item == null) return NotFound();
        return Json(new
        {
            item.Id,
            date = item.Date.ToString("yyyy-MM-dd"),
            item.Amount,
            item.CategoryId,
            account = (int)item.Account,
            item.Notes
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IncomeFormViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var income = new Income
        {
            Date = model.Date,
            Amount = model.Amount,
            CategoryId = model.CategoryId,
            Account = model.Account,
            Notes = model.Notes,
            UserId = UserId
        };

        await _incomeService.CreateAsync(income);
        TempData["Success"] = "เพิ่มรายรับเรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(IncomeFormViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var income = await _incomeService.GetByIdAsync(model.Id, UserId);
        if (income == null) return NotFound();

        income.Date = model.Date;
        income.Amount = model.Amount;
        income.CategoryId = model.CategoryId;
        income.Account = model.Account;
        income.Notes = model.Notes;

        await _incomeService.UpdateAsync(income);
        TempData["Success"] = "แก้ไขรายรับเรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _incomeService.DeleteAsync(id, UserId);
        TempData["Success"] = "ลบรายรับเรียบร้อยแล้ว";
        return Ok();
    }
}
