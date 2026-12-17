using System.ComponentModel.DataAnnotations;

namespace DGVeRe.Models;

public sealed class DangNhapViewModel { [Required(ErrorMessage = "Vui lòng nhập email")] [EmailAddress(ErrorMessage = "Email không hợp lệ")] public string Email { get; set; } = ""; [Required(ErrorMessage = "Vui lòng nhập mật khẩu")] public string MatKhau { get; set; } = ""; }
