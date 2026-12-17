namespace DGVeRe.Models;
public sealed class BaoCaoKhanViewModel
{
    public VeXe VeXe { get; set; } = new();
    public List<TramDung> LoTrinhCongBo { get; set; } = new();
}
