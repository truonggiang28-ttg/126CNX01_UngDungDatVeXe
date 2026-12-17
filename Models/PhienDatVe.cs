namespace DGVeRe.Models;

/// <summary>Trạng thái tạm của quy trình đặt vé, lưu trong Session; không giữ ghế.</summary>
public sealed class PhienDatVe
{
    public int MaChuyen { get; set; }
    public List<string> CacGhe { get; set; } = new();
    public int MaTramDon { get; set; }
    public int MaTramTra { get; set; }
    public string GhiChuDon { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
}
