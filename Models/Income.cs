using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerX.Models;

public enum AccountType
{
    Cash,
    Bank
}

public class Income
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public AccountType Account { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
