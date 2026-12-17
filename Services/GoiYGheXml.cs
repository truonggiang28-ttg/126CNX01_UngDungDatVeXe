using System.Xml.XPath;
using DGVeRe.Models;

namespace DGVeRe.Services;

public sealed class GoiYGheXml
{
    private readonly string tepGhe;
    private readonly string tepXsd;

    public GoiYGheXml(IWebHostEnvironment moiTruong)
    {
        tepGhe = Path.Combine(moiTruong.ContentRootPath,"Xml","SoDoGhe.xml");
        tepXsd = Path.Combine(moiTruong.ContentRootPath,"Xml","Schemas","SoDoGhe.xsd");
    }

    public List<GheXe> LaySoDoVaGoiY(int soGhe, HashSet<string> gheDaDat, string soThich)
    {
        var taiLieu = KiemTraXml.DocVaKiemTra(tepGhe, tepXsd);
        var loaiXe = taiLieu.XPathSelectElement($"/DanhSachSoDoGhe/LoaiXe[@soGhe='{soGhe}']")
            ?? throw new InvalidDataException($"Thiếu sơ đồ XML cho xe {soGhe} ghế.");
        // Trang thai la du lieu dong SQL Server, khong coi XML la nguon ton kho ghe.
        foreach (var ghe in loaiXe.Elements("Ghe"))
            ghe.SetAttributeValue("trangThai",gheDaDat.Contains((string?)ghe.Attribute("ma") ?? "") ? "DaDat" : "ConTrong");
        var dieuKien = soThich switch
        {
            "ItSayXe" => "@viTri='Dau'",
            "CuaSo" => "@phia='CuaSo'",
            "GheNam" => "@gheNam='true'",
            _ => "@trangThai='ConTrong'"
        };
        var duocGoiY = loaiXe.XPathSelectElements($"Ghe[{dieuKien} and @trangThai='ConTrong']")
            .Select(ghe => (string?)ghe.Attribute("ma") ?? "").ToHashSet(StringComparer.OrdinalIgnoreCase);
        return loaiXe.Elements("Ghe").Select(ghe => new GheXe
        {
            MaGhe=(string?)ghe.Attribute("ma") ?? "",
            ViTri=(string?)ghe.Attribute("viTri") ?? "",
            Phia=(string?)ghe.Attribute("phia") ?? "",
            GheNam=(bool?)ghe.Attribute("gheNam") ?? false,
            DaDat=(string?)ghe.Attribute("trangThai") == "DaDat",
            DuocGoiY=duocGoiY.Contains((string?)ghe.Attribute("ma") ?? "")
        }).ToList();
    }
}
