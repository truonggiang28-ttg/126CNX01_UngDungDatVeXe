using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Xsl;
using DGVeRe.Models;

namespace DGVeRe.Services;

public sealed class GiaoDienXml
{
    private readonly string thuMucGoc;
    public GiaoDienXml(IWebHostEnvironment moiTruong) => thuMucGoc = moiTruong.ContentRootPath;

    private string ChuyenDoi(XDocument duLieu, string tenTepXslt, XsltArgumentList? thamSo = null)
    {
        var boBienDoi = new XslCompiledTransform();
        // Mac dinh: khong cho XSLT doc tep ngoai / chay script.
        boBienDoi.Load(Path.Combine(thuMucGoc, "Xml", "Xslt", tenTepXslt), XsltSettings.Default, null);
        using var boDoc = duLieu.CreateReader();
        var ketQua = new StringBuilder();
        using var boGhi = XmlWriter.Create(ketQua, boBienDoi.OutputSettings);
        boBienDoi.Transform(boDoc, thamSo, boGhi);
        boGhi.Flush();
        return ketQua.ToString();
    }

    private void KiemTraTaiLieuSinhRa(XDocument taiLieu, string tenSchema)
    {
        var duongDanXsd = Path.Combine(thuMucGoc, "Xml", "Schemas", tenSchema);
        if (!File.Exists(duongDanXsd)) return;
        var boSchema = new XmlSchemaSet();
        boSchema.Add(null, duongDanXsd);
        taiLieu.Validate(boSchema, (_, suKien) =>
            throw new InvalidDataException($"XML sinh ra không khớp lược đồ {tenSchema}: {suKien.Message}"));
    }

    public string TaoVeHtml(VeXe ve, bool deIn)
    {
        var xml = new XDocument(new XElement("ThongTinVe",
            new XElement("MaDatCho", ve.MaDatCho), new XElement("HoTen", ve.HoTenHanhKhach),
            new XElement("SoDienThoai", ve.SoDienThoai), new XElement("DiemDi", ve.DiemDi),
            new XElement("DiemDen", ve.DiemDen), new XElement("NhaXe", ve.TenNhaXe),
            new XElement("BienSo", ve.BienSo),
            new XElement("MaNhomDatCho", ve.MaNhomDatCho),
            new XElement("GioKhoiHanh", ve.GioKhoiHanh.ToString("dd/MM/yyyy HH:mm")),
            new XElement("GioDenDuKien", ve.GioDenDuKien?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa cập nhật"),
            new XElement("Ghe", ve.MaGhe), new XElement("DiemDon", ve.TenTramDon),
            new XElement("DiaChiDon", ve.DiaChiDon),
            new XElement("DiemTra", ve.TenTramTra), new XElement("DiaChiTra", ve.DiaChiTra),
            new XElement("GhiChu", ve.GhiChuDon),
            new XElement("SoTien", ve.SoTien.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))),
            new XElement("TrangThai", ve.TrangThaiThanhToan)));
        KiemTraTaiLieuSinhRa(xml, "ThongTinVe.xsd");
        return ChuyenDoi(xml, deIn ? "VeIn.xslt" : "VeThuong.xslt");
    }

    public string TaoBaoCaoHtml(List<BaoCaoTuyen> cacTuyen, string loaiBaoCao, DateTime thangBaoCao)
    {
        var duLieu = new XDocument(new XElement("BaoCao",
            new XAttribute("loai", loaiBaoCao),
            new XAttribute("thang", thangBaoCao.ToString("MM/yyyy")),
            new XAttribute("ngayTao", DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
            new XElement("TongVe", cacTuyen.Sum(tuyen => tuyen.SoVe)),
            new XElement("TongDoanhThu", cacTuyen.Sum(tuyen => tuyen.DoanhThu).ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))),
            new XElement("DanhSachTuyen", cacTuyen.Select(tuyen => new XElement("Tuyen",
                new XElement("TenTuyen", tuyen.TenTuyen), new XElement("SoVe", tuyen.SoVe),
                new XElement("DoanhThu", tuyen.DoanhThu.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))))))));
        KiemTraTaiLieuSinhRa(duLieu, "BaoCao.xsd");
        var thuMucBaoCao = Path.Combine(thuMucGoc, "App_Data", "BaoCao");
        Directory.CreateDirectory(thuMucBaoCao);
        duLieu.Save(Path.Combine(thuMucBaoCao, "BaoCaoDuLieu.xml"));
        return ChuyenDoi(duLieu, "BaoCaoQuanTri.xslt");
    }

    public string TimKiemXslt(string duongDanXml, string tenTepXslt, string? tuKhoa, string? trangThai)
    {
        if (!File.Exists(duongDanXml))
            throw new FileNotFoundException($"Chưa có tệp XML dữ liệu: {Path.GetFileName(duongDanXml)}.");

        var boBienDoi = new XslCompiledTransform();
        boBienDoi.Load(Path.Combine(thuMucGoc, "Xml", "Xslt", tenTepXslt), XsltSettings.Default, null);

        var thamSo = new XsltArgumentList();
        thamSo.AddParam("TuKhoa", "", (tuKhoa ?? "").Trim());
        thamSo.AddParam("TrangThai", "", (trangThai ?? "").Trim());

        using var boDoc = XmlReader.Create(duongDanXml, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });
        var ketQua = new StringBuilder();
        using var boGhi = XmlWriter.Create(ketQua, boBienDoi.OutputSettings);
        boBienDoi.Transform(boDoc, thamSo, boGhi);
        boGhi.Flush();
        return ketQua.ToString();
    }
}
