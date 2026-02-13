using LedgerX.Models;
using LedgerX.ViewModels.Budget;

namespace LedgerX.Services.Interfaces;

public interface IBudgetService
{
    Task<List<BudgetStatusViewModel>> GetMonthlyBudgetsAsync(string userId, int month, int year);
    Task CreateOrUpdateAsync(Budget budget);
    Task DeleteAsync(int id, string userId);
    Task<List<BudgetStatusViewModel>> GetOverBudgetAlertsAsync(string userId, int month, int year);
}
