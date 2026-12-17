namespace DGVeRe.Models;
public sealed class ThanhToanViewModel
{
    public ChuyenXe ChuyenXe { get; set; } = new();
    public List<string> CacGhe { get; set; } = new();
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public TramDung TramDon { get; set; } = new();
    public TramDung TramTra { get; set; } = new();
    public string GhiChuDon { get; set; } = "";
    public decimal GiaMotGhe { get; set; }
    public decimal TongTien => GiaMotGhe * CacGhe.Count;
}
