using LedgerX.Models;

namespace LedgerX.Services.Interfaces;

public interface IDebtService
{
    Task<List<Debt>> GetAllAsync(string userId, DebtStatus? status = null);
    Task<Debt?> GetByIdAsync(int id, string userId);
    Task<Debt> CreateAsync(Debt debt);
    Task UpdateAsync(Debt debt);
    Task DeleteAsync(int id, string userId);
    Task AddPaymentAsync(DebtPayment payment, string userId);
}
