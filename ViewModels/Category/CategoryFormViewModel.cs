using System.ComponentModel.DataAnnotations;
using LedgerX.Models;

namespace LedgerX.ViewModels.Category;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "กรุณากรอกชื่อหมวดหมู่")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public CategoryType Type { get; set; }

    [MaxLength(7)]
    public string Color { get; set; } = "#000000";

    [MaxLength(50)]
    public string Icon { get; set; } = "bi-tag";
}
