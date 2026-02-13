using System.ComponentModel.DataAnnotations;

namespace LedgerX.ViewModels.Account;

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "กรุณากรอกรหัสผ่านปัจจุบัน")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกรหัสผ่านใหม่")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "รหัสผ่านต้องมีอย่างน้อย 6 ตัวอักษร")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณายืนยันรหัสผ่านใหม่")]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "รหัสผ่านไม่ตรงกัน")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
