using System.ComponentModel.DataAnnotations;

namespace LedgerX.ViewModels.Report;

public class ReportFilterViewModel
{
    [DataType(DataType.Date)]
    public DateTime DateFrom { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

    [DataType(DataType.Date)]
    public DateTime DateTo { get; set; } = DateTime.Today;

    public string GroupBy { get; set; } = "daily";

    public int? CategoryId { get; set; }
}
