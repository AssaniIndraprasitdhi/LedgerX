using System.ComponentModel.DataAnnotations;

namespace LedgerX.ViewModels.Budget;

public class BudgetFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกหมวดหมู่")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "กรุณากรอกงบประมาณ")]
    [Range(1, double.MaxValue, ErrorMessage = "งบประมาณต้องมากกว่า 0")]
    public decimal MonthlyLimit { get; set; }

    public int Month { get; set; }
    public int Year { get; set; }
}
