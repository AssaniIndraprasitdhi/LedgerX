namespace LedgerX.ViewModels.Report;

public class ReportResultViewModel
{
    public ReportFilterViewModel Filter { get; set; } = new();
    public List<ReportRow> Rows { get; set; } = new();
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;
    public List<LedgerX.Models.Category> Categories { get; set; } = new();
}

public class ReportRow
{
    public string Period { get; set; } = string.Empty;
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
    public decimal Balance => Income - Expense;
}
