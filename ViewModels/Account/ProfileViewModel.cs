using System.ComponentModel.DataAnnotations;

namespace LedgerX.ViewModels.Account;

public class ProfileViewModel
{
    [Required(ErrorMessage = "กรุณากรอกชื่อ-นามสกุล")]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }
}
