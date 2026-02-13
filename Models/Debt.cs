using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerX.Models;

public enum DebtStatus
{
    Unpaid,
    Partial,
    Paid
}

public class Debt
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string CreditorName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal RemainingAmount { get; set; }

    public DateTime DueDate { get; set; }

    public DebtStatus Status { get; set; } = DebtStatus.Unpaid;

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DebtPayment> Payments { get; set; } = new List<DebtPayment>();
}
