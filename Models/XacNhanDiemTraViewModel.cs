namespace DGVeRe.Models;
public sealed class XacNhanDiemTraViewModel
{
    public ChuyenXe ChuyenXe { get; set; } = new();
    public List<string> CacGhe { get; set; } = new();
    public List<TramDung> DanhSachTram { get; set; } = new();
    public int MaTramDon { get; set; }
    public string TenTramDon { get; set; } = "";
    public int MaTramTra { get; set; }
    public decimal TongTien { get; set; }
}
