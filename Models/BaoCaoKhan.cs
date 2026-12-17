namespace DGVeRe.Models;

/// <summary>Báo cáo thủ công của khách khi nghi ngờ lệch tuyến; không phải phát hiện GPS tự động.</summary>
public sealed class BaoCaoKhan
{
    public int MaBaoCao { get; set; }
    public int MaVe { get; set; }
    public int MaChuyen { get; set; }
    public int MaTaiKhoan { get; set; }
    public string MoTa { get; set; } = "";
    public string ViTriThongBao { get; set; } = "";
    public string TrangThai { get; set; } = "Moi";
    public DateTime ThoiGianBao { get; set; }
    public DateTime? ThoiGianXuLy { get; set; }
    public string GhiChuXuLy { get; set; } = "";
    public string TenNhaXe { get; set; } = "";
    public string BienSo { get; set; } = "";
    public string DiemDi { get; set; } = "";
    public string DiemDen { get; set; } = "";
    public string HoTenNguoiBao { get; set; } = "";
    public string SoDienThoaiNguoiBao { get; set; } = "";
}
