using System.ComponentModel.DataAnnotations;
using LedgerX.Models;

namespace LedgerX.ViewModels.Expense;

public class ExpenseFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกวันที่")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "กรุณากรอกจำนวนเงิน")]
    [Range(0.01, double.MaxValue, ErrorMessage = "จำนวนเงินต้องมากกว่า 0")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกหมวดหมู่")]
    public int CategoryId { get; set; }

    public PaymentChannel PaymentChannel { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public string? ExistingReceiptPath { get; set; }
}
