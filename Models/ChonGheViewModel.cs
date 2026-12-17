namespace DGVeRe.Models;

public sealed class ChonGheViewModel { public ChuyenXe ChuyenXe { get; set; } = new(); public List<GheXe> DanhSachGhe { get; set; } = new(); public List<string> GheDaChon { get; set; } = new(); public string SoThich { get; set; } = ""; }
