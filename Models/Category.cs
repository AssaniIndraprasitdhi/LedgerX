using System.ComponentModel.DataAnnotations;

namespace LedgerX.Models;

public enum CategoryType
{
    Income,
    Expense
}

public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public CategoryType Type { get; set; }

    [MaxLength(7)]
    public string Color { get; set; } = "#000000";

    [MaxLength(50)]
    public string Icon { get; set; } = "bi-tag";

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public ICollection<Income> Incomes { get; set; } = new List<Income>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
}
