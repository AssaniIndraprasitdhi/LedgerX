using LedgerX.Models;

namespace LedgerX.Services.Interfaces;

public interface IExpenseService
{
    Task<List<Expense>> GetAllAsync(string userId, int? month = null, int? year = null, int? categoryId = null);
    Task<Expense?> GetByIdAsync(int id, string userId);
    Task<Expense> CreateAsync(Expense expense);
    Task UpdateAsync(Expense expense);
    Task DeleteAsync(int id, string userId);
    Task<decimal> GetMonthlyTotalAsync(string userId, int month, int year);
    Task<Dictionary<string, decimal>> GetCategoryBreakdownAsync(string userId, int month, int year);
}
