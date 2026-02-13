using System.Security.Claims;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LedgerX.Controllers;

[Authorize]
public class ReportController : Controller
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(ReportFilterViewModel? filter)
    {
        filter ??= new ReportFilterViewModel();
        var result = await _reportService.GenerateReportAsync(UserId, filter);
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> ExportPdf([FromQuery] ReportFilterViewModel filter)
    {
        var pdf = await _reportService.ExportToPdfAsync(UserId, filter);
        return File(pdf, "application/pdf", $"LedgerX_Report_{DateTime.Now:yyyyMMdd}.pdf");
    }

    [HttpGet]
    public async Task<IActionResult> ExportExcel([FromQuery] ReportFilterViewModel filter)
    {
        var excel = await _reportService.ExportToExcelAsync(UserId, filter);
        return File(excel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"LedgerX_Report_{DateTime.Now:yyyyMMdd}.xlsx");
    }
}
