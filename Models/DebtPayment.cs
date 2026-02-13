using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerX.Models;

public class DebtPayment
{
    public int Id { get; set; }

    public int DebtId { get; set; }
    public Debt Debt { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaidDate { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}
