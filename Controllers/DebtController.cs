using System.Security.Claims;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Debt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LedgerX.Controllers;

[Authorize]
public class DebtController : Controller
{
    private readonly IDebtService _debtService;

    public DebtController(IDebtService debtService)
    {
        _debtService = debtService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(int? status)
    {
        DebtStatus? filter = status.HasValue ? (DebtStatus)status.Value : null;
        var debts = await _debtService.GetAllAsync(UserId, filter);
        ViewBag.StatusFilter = status;
        return View(debts);
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _debtService.GetByIdAsync(id, UserId);
        if (item == null) return NotFound();
        return Json(new
        {
            item.Id,
            item.CreditorName,
            item.TotalAmount,
            item.RemainingAmount,
            dueDate = item.DueDate.ToString("yyyy-MM-dd"),
            status = (int)item.Status,
            item.Notes,
            payments = item.Payments.Select(p => new
            {
                p.Id,
                p.Amount,
                paidDate = p.PaidDate.ToString("yyyy-MM-dd"),
                p.Notes
            })
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DebtFormViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var debt = new Debt
        {
            CreditorName = model.CreditorName,
            TotalAmount = model.TotalAmount,
            DueDate = model.DueDate,
            Notes = model.Notes,
            UserId = UserId
        };

        await _debtService.CreateAsync(debt);
        TempData["Success"] = "เพิ่มหนี้สินเรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DebtFormViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var debt = await _debtService.GetByIdAsync(model.Id, UserId);
        if (debt == null) return NotFound();

        debt.CreditorName = model.CreditorName;
        debt.TotalAmount = model.TotalAmount;
        debt.DueDate = model.DueDate;
        debt.Notes = model.Notes;
        debt.RemainingAmount = debt.TotalAmount - debt.Payments.Sum(p => p.Amount);
        debt.Status = debt.RemainingAmount <= 0 ? DebtStatus.Paid :
                      debt.Payments.Any() ? DebtStatus.Partial : DebtStatus.Unpaid;

        await _debtService.UpdateAsync(debt);
        TempData["Success"] = "แก้ไขหนี้สินเรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _debtService.DeleteAsync(id, UserId);
        TempData["Success"] = "ลบหนี้สินเรียบร้อยแล้ว";
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPayment(DebtPaymentFormViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var payment = new DebtPayment
        {
            DebtId = model.DebtId,
            Amount = model.Amount,
            PaidDate = model.PaidDate,
            Notes = model.Notes
        };

        await _debtService.AddPaymentAsync(payment, UserId);
        TempData["Success"] = "บันทึกการชำระเรียบร้อยแล้ว";
        return Ok();
    }
}
