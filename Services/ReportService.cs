using ClosedXML.Excel;
using LedgerX.Data;
using LedgerX.Services.Interfaces;
using LedgerX.ViewModels.Report;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LedgerX.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _db;

    public ReportService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ReportResultViewModel> GenerateReportAsync(string userId, ReportFilterViewModel filter)
    {
        var incomes = await _db.Incomes
            .Where(i => i.UserId == userId && i.Date >= filter.DateFrom && i.Date <= filter.DateTo)
            .ToListAsync();

        var expenses = await _db.Expenses
            .Where(e => e.UserId == userId && e.Date >= filter.DateFrom && e.Date <= filter.DateTo)
            .ToListAsync();

        if (filter.CategoryId.HasValue)
        {
            incomes = incomes.Where(i => i.CategoryId == filter.CategoryId.Value).ToList();
            expenses = expenses.Where(e => e.CategoryId == filter.CategoryId.Value).ToList();
        }

        var rows = new List<ReportRow>();

        switch (filter.GroupBy)
        {
            case "daily":
                var allDates = incomes.Select(i => i.Date.Date)
                    .Union(expenses.Select(e => e.Date.Date))
                    .Distinct().OrderBy(d => d);
                foreach (var date in allDates)
                {
                    rows.Add(new ReportRow
                    {
                        Period = date.ToString("dd/MM/yyyy"),
                        Income = incomes.Where(i => i.Date.Date == date).Sum(i => i.Amount),
                        Expense = expenses.Where(e => e.Date.Date == date).Sum(e => e.Amount)
                    });
                }
                break;

            case "monthly":
                var allMonths = incomes.Select(i => new { i.Date.Year, i.Date.Month })
                    .Union(expenses.Select(e => new { e.Date.Year, e.Date.Month }))
                    .Distinct().OrderBy(d => d.Year).ThenBy(d => d.Month);
                foreach (var period in allMonths)
                {
                    rows.Add(new ReportRow
                    {
                        Period = $"{period.Month:D2}/{period.Year}",
                        Income = incomes.Where(i => i.Date.Month == period.Month && i.Date.Year == period.Year).Sum(i => i.Amount),
                        Expense = expenses.Where(e => e.Date.Month == period.Month && e.Date.Year == period.Year).Sum(e => e.Amount)
                    });
                }
                break;

            case "yearly":
                var allYears = incomes.Select(i => i.Date.Year)
                    .Union(expenses.Select(e => e.Date.Year))
                    .Distinct().OrderBy(y => y);
                foreach (var year in allYears)
                {
                    rows.Add(new ReportRow
                    {
                        Period = year.ToString(),
                        Income = incomes.Where(i => i.Date.Year == year).Sum(i => i.Amount),
                        Expense = expenses.Where(e => e.Date.Year == year).Sum(e => e.Amount)
                    });
                }
                break;
        }

        var categories = await _db.Categories.Where(c => c.UserId == userId).OrderBy(c => c.Name).ToListAsync();

        return new ReportResultViewModel
        {
            Filter = filter,
            Rows = rows,
            TotalIncome = incomes.Sum(i => i.Amount),
            TotalExpense = expenses.Sum(e => e.Amount),
            Categories = categories
        };
    }

    public async Task<byte[]> ExportToPdfAsync(string userId, ReportFilterViewModel filter)
    {
        var report = await GenerateReportAsync(userId, filter);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("LedgerX - Financial Report").Bold().FontSize(18);
                    col.Item().Text($"{report.Filter.DateFrom:dd/MM/yyyy} - {report.Filter.DateTo:dd/MM/yyyy}").FontSize(12);
                    col.Item().PaddingBottom(10);
                });

                page.Content().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Background("#f0f0f0").Padding(10).Column(c =>
                        {
                            c.Item().Text("Total Income").Bold();
                            c.Item().Text($"{report.TotalIncome:N2}");
                        });
                        row.ConstantItem(10);
                        row.RelativeItem().Background("#f0f0f0").Padding(10).Column(c =>
                        {
                            c.Item().Text("Total Expense").Bold();
                            c.Item().Text($"{report.TotalExpense:N2}");
                        });
                        row.ConstantItem(10);
                        row.RelativeItem().Background("#f0f0f0").Padding(10).Column(c =>
                        {
                            c.Item().Text("Balance").Bold();
                            c.Item().Text($"{report.Balance:N2}");
                        });
                    });

                    col.Item().PaddingTop(20);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background("#000").Padding(5).Text("Period").FontColor("#fff").Bold();
                            header.Cell().Background("#000").Padding(5).Text("Income").FontColor("#fff").Bold();
                            header.Cell().Background("#000").Padding(5).Text("Expense").FontColor("#fff").Bold();
                            header.Cell().Background("#000").Padding(5).Text("Balance").FontColor("#fff").Bold();
                        });

                        foreach (var row in report.Rows)
                        {
                            table.Cell().BorderBottom(1).BorderColor("#ddd").Padding(5).Text(row.Period);
                            table.Cell().BorderBottom(1).BorderColor("#ddd").Padding(5).Text($"{row.Income:N2}");
                            table.Cell().BorderBottom(1).BorderColor("#ddd").Padding(5).Text($"{row.Expense:N2}");
                            table.Cell().BorderBottom(1).BorderColor("#ddd").Padding(5).Text($"{row.Balance:N2}");
                        }
                    });
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Generated by LedgerX - ");
                    x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                });
            });
        });

        return document.GeneratePdf();
    }

    public async Task<byte[]> ExportToExcelAsync(string userId, ReportFilterViewModel filter)
    {
        var report = await GenerateReportAsync(userId, filter);

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Report");

        sheet.Cell(1, 1).Value = "LedgerX - Financial Report";
        sheet.Cell(1, 1).Style.Font.Bold = true;
        sheet.Cell(1, 1).Style.Font.FontSize = 14;
        sheet.Range(1, 1, 1, 4).Merge();

        sheet.Cell(2, 1).Value = $"{report.Filter.DateFrom:dd/MM/yyyy} - {report.Filter.DateTo:dd/MM/yyyy}";
        sheet.Range(2, 1, 2, 4).Merge();

        sheet.Cell(4, 1).Value = "Total Income";
        sheet.Cell(4, 2).Value = report.TotalIncome;
        sheet.Cell(4, 2).Style.NumberFormat.Format = "#,##0.00";
        sheet.Cell(5, 1).Value = "Total Expense";
        sheet.Cell(5, 2).Value = report.TotalExpense;
        sheet.Cell(5, 2).Style.NumberFormat.Format = "#,##0.00";
        sheet.Cell(6, 1).Value = "Balance";
        sheet.Cell(6, 2).Value = report.Balance;
        sheet.Cell(6, 2).Style.NumberFormat.Format = "#,##0.00";

        var headerRow = 8;
        sheet.Cell(headerRow, 1).Value = "Period";
        sheet.Cell(headerRow, 2).Value = "Income";
        sheet.Cell(headerRow, 3).Value = "Expense";
        sheet.Cell(headerRow, 4).Value = "Balance";

        var headerRange = sheet.Range(headerRow, 1, headerRow, 4);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.Black;
        headerRange.Style.Font.FontColor = XLColor.White;

        for (int i = 0; i < report.Rows.Count; i++)
        {
            var row = report.Rows[i];
            sheet.Cell(headerRow + 1 + i, 1).Value = row.Period;
            sheet.Cell(headerRow + 1 + i, 2).Value = row.Income;
            sheet.Cell(headerRow + 1 + i, 2).Style.NumberFormat.Format = "#,##0.00";
            sheet.Cell(headerRow + 1 + i, 3).Value = row.Expense;
            sheet.Cell(headerRow + 1 + i, 3).Style.NumberFormat.Format = "#,##0.00";
            sheet.Cell(headerRow + 1 + i, 4).Value = row.Balance;
            sheet.Cell(headerRow + 1 + i, 4).Style.NumberFormat.Format = "#,##0.00";
        }

        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
