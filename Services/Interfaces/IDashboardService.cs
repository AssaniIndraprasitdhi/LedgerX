using LedgerX.ViewModels.Dashboard;

namespace LedgerX.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardDataAsync(string userId, int month, int year);
}
