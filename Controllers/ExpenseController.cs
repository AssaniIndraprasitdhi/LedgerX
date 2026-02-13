using System.Security.Claims;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Expense;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LedgerX.Controllers;

[Authorize]
public class ExpenseController : Controller
{
    private readonly IExpenseService _expenseService;
    private readonly ICategoryService _categoryService;
    private readonly IFileService _fileService;

    public ExpenseController(IExpenseService expenseService, ICategoryService categoryService, IFileService fileService)
    {
        _expenseService = expenseService;
        _categoryService = categoryService;
        _fileService = fileService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(int? month, int? year, int? categoryId)
    {
        var m = month ?? DateTime.Today.Month;
        var y = year ?? DateTime.Today.Year;
        var items = await _expenseService.GetAllAsync(UserId, m, y, categoryId);
        var categories = await _categoryService.GetAllAsync(UserId, CategoryType.Expense);

        ViewBag.Categories = categories;
        ViewBag.Month = m;
        ViewBag.Year = y;
        ViewBag.CategoryId = categoryId;
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _expenseService.GetByIdAsync(id, UserId);
        if (item == null) return NotFound();
        return Json(new
        {
            item.Id,
            date = item.Date.ToString("yyyy-MM-dd"),
            item.Amount,
            item.CategoryId,
            paymentChannel = (int)item.PaymentChannel,
            item.Notes,
            item.ReceiptPath
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExpenseFormViewModel model, IFormFile? receipt)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        string? receiptPath = null;
        if (receipt != null)
        {
            try { receiptPath = await _fileService.SaveReceiptAsync(receipt, UserId); }
            catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
        }

        var expense = new Expense
        {
            Date = model.Date,
            Amount = model.Amount,
            CategoryId = model.CategoryId,
            PaymentChannel = model.PaymentChannel,
            Notes = model.Notes,
            ReceiptPath = receiptPath,
            UserId = UserId
        };

        await _expenseService.CreateAsync(expense);
        TempData["Success"] = "เพิ่มรายจ่ายเรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ExpenseFormViewModel model, IFormFile? receipt)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var expense = await _expenseService.GetByIdAsync(model.Id, UserId);
        if (expense == null) return NotFound();

        if (receipt != null)
        {
            try
            {
                if (!string.IsNullOrEmpty(expense.ReceiptPath))
                    _fileService.DeleteReceipt(expense.ReceiptPath);
                expense.ReceiptPath = await _fileService.SaveReceiptAsync(receipt, UserId);
            }
            catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
        }

        expense.Date = model.Date;
        expense.Amount = model.Amount;
        expense.CategoryId = model.CategoryId;
        expense.PaymentChannel = model.PaymentChannel;
        expense.Notes = model.Notes;

        await _expenseService.UpdateAsync(expense);
        TempData["Success"] = "แก้ไขรายจ่ายเรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var expense = await _expenseService.GetByIdAsync(id, UserId);
        if (expense != null && !string.IsNullOrEmpty(expense.ReceiptPath))
            _fileService.DeleteReceipt(expense.ReceiptPath);

        await _expenseService.DeleteAsync(id, UserId);
        TempData["Success"] = "ลบรายจ่ายเรียบร้อยแล้ว";
        return Ok();
    }
}
