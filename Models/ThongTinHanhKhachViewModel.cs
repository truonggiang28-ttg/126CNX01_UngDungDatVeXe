namespace DGVeRe.Models;
public sealed class ThongTinHanhKhachViewModel
{
    public ChuyenXe ChuyenXe { get; set; } = new();
    public List<string> CacGhe { get; set; } = new();
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public decimal TongTien { get; set; }
}
