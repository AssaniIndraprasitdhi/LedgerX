namespace LedgerX.ViewModels.Budget;

public class BudgetStatusViewModel
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = "#000000";
    public string CategoryIcon { get; set; } = "bi-tag";
    public int CategoryId { get; set; }
    public decimal MonthlyLimit { get; set; }
    public decimal Spent { get; set; }
    public decimal Remaining => MonthlyLimit - Spent;
    public double Percentage => MonthlyLimit > 0 ? (double)(Spent / MonthlyLimit * 100) : 0;
    public string Status => Percentage >= 100 ? "over" : Percentage >= 80 ? "warning" : "normal";
}
