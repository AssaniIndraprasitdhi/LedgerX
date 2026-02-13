using LedgerX.Data;
using LedgerX.Models;
using LedgerX.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LedgerX.Services;

public class DebtService : IDebtService
{
    private readonly ApplicationDbContext _db;

    public DebtService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Debt>> GetAllAsync(string userId, DebtStatus? status = null)
    {
        var query = _db.Debts.Include(d => d.Payments).Where(d => d.UserId == userId);

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        return await query.OrderBy(d => d.DueDate).ToListAsync();
    }

    public async Task<Debt?> GetByIdAsync(int id, string userId)
    {
        return await _db.Debts.Include(d => d.Payments)
            .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);
    }

    public async Task<Debt> CreateAsync(Debt debt)
    {
        debt.RemainingAmount = debt.TotalAmount;
        debt.Status = DebtStatus.Unpaid;
        _db.Debts.Add(debt);
        await _db.SaveChangesAsync();
        return debt;
    }

    public async Task UpdateAsync(Debt debt)
    {
        _db.Debts.Update(debt);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var debt = await _db.Debts.FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);
        if (debt == null) return;
        _db.Debts.Remove(debt);
        await _db.SaveChangesAsync();
    }

    public async Task AddPaymentAsync(DebtPayment payment, string userId)
    {
        var debt = await _db.Debts.Include(d => d.Payments)
            .FirstOrDefaultAsync(d => d.Id == payment.DebtId && d.UserId == userId);
        if (debt == null) return;

        debt.Payments.Add(payment);
        debt.RemainingAmount = debt.TotalAmount - debt.Payments.Sum(p => p.Amount);
        if (debt.RemainingAmount <= 0)
        {
            debt.RemainingAmount = 0;
            debt.Status = DebtStatus.Paid;
        }
        else
        {
            debt.Status = DebtStatus.Partial;
        }

        await _db.SaveChangesAsync();
    }
}
