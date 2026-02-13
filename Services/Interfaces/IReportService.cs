using LedgerX.ViewModels.Report;

namespace LedgerX.Services.Interfaces;

public interface IReportService
{
    Task<ReportResultViewModel> GenerateReportAsync(string userId, ReportFilterViewModel filter);
    Task<byte[]> ExportToPdfAsync(string userId, ReportFilterViewModel filter);
    Task<byte[]> ExportToExcelAsync(string userId, ReportFilterViewModel filter);
}
