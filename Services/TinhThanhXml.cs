using DGVeRe.Models;
namespace DGVeRe.Services;

/// <summary>Danh mục tỉnh/thành đọc từ XML và được xác thực bằng XSD.</summary>
public sealed class TinhThanhXml
{
    private readonly string thuMuc;
    public TinhThanhXml(IWebHostEnvironment moiTruong) => thuMuc = moiTruong.ContentRootPath;
    public List<string> LayDanhSachTinh()
    {
        var duLieu = KiemTraXml.DocVaKiemTra(
            Path.Combine(thuMuc,"Xml","TinhThanh.xml"),
            Path.Combine(thuMuc,"Xml","Schemas","TinhThanh.xsd"));
        return duLieu.Root!.Elements("TinhThanh")
            .Select(tinh => (string?)tinh.Attribute("ten") ?? "")
            .Where(ten => ten.Length > 0).ToList();
    }
    public bool LaTinhHopLe(string? tenTinh) =>
        !string.IsNullOrWhiteSpace(tenTinh) && LayDanhSachTinh().Contains(tenTinh, StringComparer.OrdinalIgnoreCase);
}
