using System.ComponentModel.DataAnnotations;

namespace DGVeRe.Models;

public sealed class DangKyViewModel { [Required] public string HoTen { get; set; } = ""; [Required, EmailAddress] public string Email { get; set; } = ""; [Required, MinLength(6)] public string MatKhau { get; set; } = ""; }
