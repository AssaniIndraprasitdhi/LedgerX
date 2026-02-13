using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerX.Models;

public class Budget
{
    public int Id { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal MonthlyLimit { get; set; }

    public int Month { get; set; }
    public int Year { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
}
