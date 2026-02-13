using System.ComponentModel.DataAnnotations;

namespace LedgerX.ViewModels.Debt;

public class DebtPaymentFormViewModel
{
    public int DebtId { get; set; }

    [Required(ErrorMessage = "กรุณากรอกจำนวนเงิน")]
    [Range(0.01, double.MaxValue, ErrorMessage = "จำนวนเงินต้องมากกว่า 0")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกวันที่จ่าย")]
    [DataType(DataType.Date)]
    public DateTime PaidDate { get; set; } = DateTime.Today;

    [MaxLength(500)]
    public string? Notes { get; set; }
}
