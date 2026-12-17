namespace DGVeRe.Models;
public sealed class KetQuaDatVeViewModel
{
    public List<VeXe> DanhSachVe { get; set; } = new();
    public decimal TongTien => DanhSachVe.Sum(ve => ve.SoTien);
}
