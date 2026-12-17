using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using DGVeRe.Services;
using Microsoft.AspNetCore.Mvc;

namespace DGVeRe.Controllers.XmlDichVu;

/// <summary>
/// Cung cấp RSS 2.0 Feed và các endpoint XML Web Service chuẩn application/xml.
/// </summary>
public sealed class XmlDichVuController : Controller
{
    private readonly KhoDuLieuSql khoDuLieu;
    private readonly GiaVeXml giaVeXml;
    private readonly DongBoXmlSql dongBoXml;
    private readonly IWebHostEnvironment moiTruong;

    public XmlDichVuController(
        KhoDuLieuSql khoDuLieu,
        GiaVeXml giaVeXml,
        DongBoXmlSql dongBoXml,
        IWebHostEnvironment moiTruong)
    {
        this.khoDuLieu = khoDuLieu;
        this.giaVeXml = giaVeXml;
        this.dongBoXml = dongBoXml;
        this.moiTruong = moiTruong;
    }

    [HttpGet("/rss/chuyen-xe.xml")]
    public IActionResult RssChuyenXe()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var rssXml = dongBoXml.TaoRssChuyenXeXml(baseUrl);
        return Content(rssXml, "application/rss+xml; charset=utf-8");
    }

    [HttpGet("/api/xml/chuyen-xe")]
    public IActionResult ChuyenXeXml(string? diemDi, string? diemDen)
    {
        var thoiDiem = DateTime.Now;
        var danhSach = khoDuLieu.TimChuyen(diemDi, diemDen, null);
        var taiLieu = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("KetQuaChuyenXe",
                new XAttribute("thoiDiem", thoiDiem.ToString("dd/MM/yyyy HH:mm:ss")),
                new XAttribute("tongSo", danhSach.Count),
                danhSach.Select(c =>
                {
                    var (giaSau, cacQuyTac) = giaVeXml.TinhGiaChiTiet(c, thoiDiem);
                    return new XElement("ChuyenXe",
                        new XAttribute("maChuyen", c.MaChuyen),
                        new XElement("DiemDi", c.DiemDi),
                        new XElement("DiemDen", c.DiemDen),
                        new XElement("NhaXe", c.TenNhaXe),
                        new XElement("BienSo", c.BienSo),
                        new XElement("LoaiXe", c.LoaiXe),
                        new XElement("SoGhe", c.SoGhe),
                        new XElement("GioKhoiHanh", c.GioKhoiHanh.ToString("yyyy-MM-ddTHH:mm:ss")),
                        new XElement("GioDenDuKien", c.GioDenDuKien?.ToString("yyyy-MM-ddTHH:mm:ss") ?? ""),
                        new XElement("GiaCoBan", c.GiaCoBan.ToString("0", CultureInfo.InvariantCulture)),
                        new XElement("GiaSauQuyTac", giaSau.ToString("0", CultureInfo.InvariantCulture)),
                        new XElement("QuyTacApDung", cacQuyTac.Select(q => new XElement("QuyTac",
                            new XAttribute("ma", q.MaQuyTac),
                            new XAttribute("phanTram", q.PhanTram.ToString("0.##", CultureInfo.InvariantCulture))))));
                })));
        return Content(ChuyenThanhChuoiXml(taiLieu), "application/xml; charset=utf-8");
    }

    [HttpGet("/api/xml/tinh-gia")]
    public IActionResult TinhGiaXml(int maChuyen)
    {
        if (maChuyen <= 0)
            return TaoLoiXml(400, "Mã chuyến phải lớn hơn 0.");

        var chuyen = khoDuLieu.LayChuyen(maChuyen);
        if (chuyen is null)
            return TaoLoiXml(404, $"Không tìm thấy chuyến xe #{maChuyen}.");

        var thoiDiem = DateTime.Now;
        var (giaCuoi, cacQuyTac) = giaVeXml.TinhGiaChiTiet(chuyen, thoiDiem);
        var taiLieu = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("KetQuaTinhGia",
                new XAttribute("maChuyen", chuyen.MaChuyen),
                new XAttribute("thoiDiemTinh", thoiDiem.ToString("yyyy-MM-ddTHH:mm:ss")),
                new XElement("Tuyen", $"{chuyen.DiemDi} → {chuyen.DiemDen}"),
                new XElement("GioKhoiHanh", chuyen.GioKhoiHanh.ToString("yyyy-MM-ddTHH:mm:ss")),
                new XElement("GiaCoBan", chuyen.GiaCoBan.ToString("0", CultureInfo.InvariantCulture)),
                new XElement("GiaCuoiCung", giaCuoi.ToString("0", CultureInfo.InvariantCulture)),
                new XElement("DanhSachQuyTacApDung",
                    cacQuyTac.Select(q => new XElement("QuyTac",
                        new XAttribute("ma", q.MaQuyTac),
                        new XAttribute("loai", q.Loai),
                        new XAttribute("phanTram", q.PhanTram.ToString("0.##", CultureInfo.InvariantCulture)),
                        new XElement("GiaSauKhiApDung", q.GiaSauKhiApDung.ToString("0", CultureInfo.InvariantCulture)))))));
        return Content(ChuyenThanhChuoiXml(taiLieu), "application/xml; charset=utf-8");
    }

    [HttpGet("/api/xml/tra-cuu-ve")]
    public IActionResult TraCuuVeXml(string maDatCho)
    {
        if (string.IsNullOrWhiteSpace(maDatCho))
            return TaoLoiXml(400, "Vui lòng truyền tham số maDatCho.");

        var ve = khoDuLieu.LayVeTheoMaDatCho(maDatCho);
        if (ve is null)
            return TaoLoiXml(404, $"Không tìm thấy vé có mã đặt chỗ '{maDatCho.Trim()}'.");

        var taiLieu = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("ThongTinVe",
                new XElement("MaDatCho", ve.MaDatCho),
                new XElement("HoTen", ve.HoTenHanhKhach),
                new XElement("SoDienThoai", CheSoDienThoai(ve.SoDienThoai)),
                new XElement("DiemDi", ve.DiemDi),
                new XElement("DiemDen", ve.DiemDen),
                new XElement("NhaXe", ve.TenNhaXe),
                new XElement("BienSo", ve.BienSo),
                new XElement("MaNhomDatCho", ve.MaNhomDatCho),
                new XElement("GioKhoiHanh", ve.GioKhoiHanh.ToString("dd/MM/yyyy HH:mm")),
                new XElement("GioDenDuKien", ve.GioDenDuKien?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa cập nhật"),
                new XElement("Ghe", ve.MaGhe),
                new XElement("DiemDon", ve.TenTramDon),
                new XElement("DiaChiDon", ve.DiaChiDon),
                new XElement("DiemTra", ve.TenTramTra),
                new XElement("DiaChiTra", ve.DiaChiTra),
                new XElement("GhiChu", ve.GhiChuDon),
                new XElement("SoTien", ve.SoTien.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))),
                new XElement("TrangThai", ve.TrangThaiThanhToan)));

        var duongDanXsd = Path.Combine(moiTruong.ContentRootPath, "Xml", "Schemas", "ThongTinVe.xsd");
        var chuoiXml = ChuyenThanhChuoiXml(taiLieu);
        var kiemTra = KiemTraXml.KiemTraChiTiet(chuoiXml, duongDanXsd, "ThongTinVe", "ThongTinVe.xsd");
        if (!kiemTra.HopLe)
            return TaoLoiXml(500, "XML vé sinh ra không khớp ThongTinVe.xsd.");

        return Content(chuoiXml, "application/xml; charset=utf-8");
    }

    [HttpGet("/api/xml/tinh-thanh")]
    public IActionResult TinhThanhXml()
    {
        var xml = KiemTraXml.DocVaKiemTra(
            Path.Combine(moiTruong.ContentRootPath, "Xml", "TinhThanh.xml"),
            Path.Combine(moiTruong.ContentRootPath, "Xml", "Schemas", "TinhThanh.xsd"));
        return Content(ChuyenThanhChuoiXml(xml), "application/xml; charset=utf-8");
    }

    [HttpGet("/api/xml/quy-tac-gia")]
    public IActionResult QuyTacGiaXml()
    {
        var xml = KiemTraXml.DocVaKiemTra(
            Path.Combine(moiTruong.ContentRootPath, "Xml", "QuyTacGiaVe.xml"),
            Path.Combine(moiTruong.ContentRootPath, "Xml", "Schemas", "QuyTacGiaVe.xsd"));
        return Content(ChuyenThanhChuoiXml(xml), "application/xml; charset=utf-8");
    }

    private ContentResult TaoLoiXml(int maTrangThai, string thongDiep)
    {
        var loi = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("LoiDichVuXml",
                new XAttribute("maTrangThai", maTrangThai),
                new XElement("ThongDiep", thongDiep)));
        return new ContentResult
        {
            StatusCode = maTrangThai,
            ContentType = "application/xml; charset=utf-8",
            Content = ChuyenThanhChuoiXml(loi)
        };
    }

    private static string ChuyenThanhChuoiXml(XDocument taiLieu)
    {
        using var boGhiChuoi = new StringWriter();
        using (var boGhiXml = XmlWriter.Create(boGhiChuoi, new XmlWriterSettings
        {
            Indent = true,
            Encoding = new UTF8Encoding(false)
        }))
        {
            taiLieu.Save(boGhiXml);
        }
        return boGhiChuoi.ToString();
    }

    private static string CheSoDienThoai(string sdt)
    {
        sdt = (sdt ?? "").Trim();
        if (sdt.Length <= 5) return "***";
        return $"{sdt[..3]}****{sdt[^3..]}";
    }
}
