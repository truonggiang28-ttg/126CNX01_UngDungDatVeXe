namespace DGVeRe.Models;
public sealed class XacNhanDiemDonViewModel
{
    public ChuyenXe ChuyenXe { get; set; } = new();
    public List<string> CacGhe { get; set; } = new();
    public List<TramDung> DanhSachTram { get; set; } = new();
    public int MaTramDon { get; set; }
    public string GhiChuDon { get; set; } = "";
    public decimal TongTien { get; set; }
}
