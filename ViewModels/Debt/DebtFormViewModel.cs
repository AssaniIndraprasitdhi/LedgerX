using System.ComponentModel.DataAnnotations;

namespace LedgerX.ViewModels.Debt;

public class DebtFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "กรุณากรอกชื่อเจ้าหนี้")]
    [MaxLength(200)]
    public string CreditorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกจำนวนเงิน")]
    [Range(0.01, double.MaxValue, ErrorMessage = "จำนวนเงินต้องมากกว่า 0")]
    public decimal TotalAmount { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกวันครบกำหนด")]
    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; } = DateTime.Today.AddMonths(1);

    [MaxLength(500)]
    public string? Notes { get; set; }
}
