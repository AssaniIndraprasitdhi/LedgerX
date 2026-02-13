using LedgerX.Models;

namespace LedgerX.Services.Interfaces;

public interface IIncomeService
{
    Task<List<Income>> GetAllAsync(string userId, int? month = null, int? year = null, int? categoryId = null);
    Task<Income?> GetByIdAsync(int id, string userId);
    Task<Income> CreateAsync(Income income);
    Task UpdateAsync(Income income);
    Task DeleteAsync(int id, string userId);
    Task<decimal> GetMonthlyTotalAsync(string userId, int month, int year);
}
