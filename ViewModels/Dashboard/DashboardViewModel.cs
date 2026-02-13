using LedgerX.ViewModels.Budget;

namespace LedgerX.ViewModels.Dashboard;

public class DashboardViewModel
{
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal ProfitLoss => TotalIncome - TotalExpense;
    public List<ChartDataPoint> ExpenseBreakdown { get; set; } = new();
    public List<MonthlyTrend> MonthlyTrends { get; set; } = new();
    public List<BudgetStatusViewModel> BudgetAlerts { get; set; } = new();
}

public class ChartDataPoint
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string Color { get; set; } = "#000000";
}

public class MonthlyTrend
{
    public string Label { get; set; } = string.Empty;
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
}
