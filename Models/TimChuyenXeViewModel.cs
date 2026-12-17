namespace DGVeRe.Models;

public sealed class TimChuyenXeViewModel { public string? DiemDi { get; set; } public string? DiemDen { get; set; } public DateTime? NgayDi { get; set; } public List<ChuyenXe> DanhSachChuyen { get; set; } = new(); }
