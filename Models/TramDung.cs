namespace DGVeRe.Models;

public sealed class TramDung { public int MaTram { get; set; } public int MaTuyen { get; set; } public string TenTram { get; set; } = ""; public string DiaChi { get; set; } = ""; public int ThuTu { get; set; } public bool LaDiemDon { get; set; } public bool LaDiemTra { get; set; } public int? MaNhaXe { get; set; } public int PhutSauXuatBen { get; set; } }
