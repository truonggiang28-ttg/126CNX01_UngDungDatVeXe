using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using DGVeRe.Models;

namespace DGVeRe.Services;

/// <summary>
/// Quản lý đồng bộ hai chiều SQL Server <-> XML, thao tác XML DOM (XmlDocument)
/// và xuất RSS 2.0 feed cho đồ án môn Công nghệ XML.
/// </summary>
public sealed class DongBoXmlSql
{
    public sealed record CauHinhBangXml(
        string TenBang,
        string TieuDe,
        string TenTepXml,
        string TenTepSchema,
        string TenTepXslt,
        string TenTheGoc,
        string TenTheCon,
        bool HoTroSuaDom,
        bool HoTroDongBoSql);

    private static readonly IReadOnlyList<CauHinhBangXml> DanhMucBang = new[]
    {
        new CauHinhBangXml("NhaXe", "Nhà xe hợp tác", "NhaXe.xml", "NhaXeDuLieu.xsd", "TimKiemNhaXe.xslt", "DanhSachNhaXe", "NhaXe", true, true),
        new CauHinhBangXml("TuyenDuong", "Tuyến đường", "TuyenDuong.xml", "TuyenDuongDuLieu.xsd", "TimKiemTuyenDuong.xslt", "DanhSachTuyenDuong", "TuyenDuong", true, true),
        new CauHinhBangXml("XeKhach", "Xe khách", "XeKhach.xml", "XeKhachDuLieu.xsd", "", "DanhSachXeKhach", "XeKhach", false, false),
        new CauHinhBangXml("ChuyenXe", "Chuyến xe", "ChuyenXe.xml", "ChuyenXeDuLieu.xsd", "TimKiemChuyenXe.xslt", "DanhSachChuyenXe", "ChuyenXe", false, false),
        new CauHinhBangXml("VeXe", "Vé xe", "VeXe.xml", "VeXeDuLieu.xsd", "TimKiemVeXe.xslt", "DanhSachVeXe", "VeXe", false, false)
    };

    private static readonly IReadOnlyList<string> DanhMucSchema = new[]
    {
        "QuyTacGiaVe",
        "SoDoGhe",
        "TinhThanh",
        "NhaXeDuLieu",
        "TuyenDuongDuLieu",
        "XeKhachDuLieu",
        "ChuyenXeDuLieu",
        "VeXeDuLieu",
        "ThongTinVe",
        "BaoCao"
    };

    private readonly string thuMucGoc;
    private readonly string thuMucXmlDb;
    private readonly string thuMucSchemas;
    private readonly KhoDuLieuSql khoDuLieu;
    private readonly GiaVeXml giaVeXml;
    private readonly TinhThanhXml tinhThanhXml;
    private readonly object khoaGhi = new();

    public DongBoXmlSql(
        IWebHostEnvironment moiTruong,
        KhoDuLieuSql khoDuLieu,
        GiaVeXml giaVeXml,
        TinhThanhXml tinhThanhXml)
    {
        thuMucGoc = moiTruong.ContentRootPath;
        thuMucXmlDb = Path.Combine(thuMucGoc, "App_Data", "XmlDb");
        thuMucSchemas = Path.Combine(thuMucGoc, "Xml", "Schemas");
        this.khoDuLieu = khoDuLieu;
        this.giaVeXml = giaVeXml;
        this.tinhThanhXml = tinhThanhXml;
        Directory.CreateDirectory(thuMucXmlDb);
    }

    public IReadOnlyList<CauHinhBangXml> LayDanhMucBang() => DanhMucBang;
    public IReadOnlyList<string> LayDanhSachSchema() => DanhMucSchema;

    public CauHinhBangXml LayCauHinhBang(string tenBang) =>
        DanhMucBang.FirstOrDefault(b => string.Equals(b.TenBang, tenBang, StringComparison.OrdinalIgnoreCase))
        ?? throw new ArgumentException($"Bảng XML '{tenBang}' không được hỗ trợ.");

    public string LayDuongDanTepXml(string tenBang) =>
        Path.Combine(thuMucXmlDb, LayCauHinhBang(tenBang).TenTepXml);

    public string LayDuongDanSchema(string tenSchema)
    {
        var chuan = DanhMucSchema.FirstOrDefault(s =>
            string.Equals(s, tenSchema, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Lược đồ XSD '{tenSchema}' không tồn tại.");
        return Path.Combine(thuMucSchemas, $"{chuan}.xsd");
    }

    public int XuatBangRaXml(string tenBang)
    {
        var cauHinh = LayCauHinhBang(tenBang);
        var taiLieu = new XmlDocument();
        taiLieu.AppendChild(taiLieu.CreateXmlDeclaration("1.0", "utf-8", null));
        var goc = taiLieu.CreateElement(cauHinh.TenTheGoc);
        goc.SetAttribute("ngayXuat", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
        goc.SetAttribute("nguon", "SQLServer:DGVeRe");
        taiLieu.AppendChild(goc);

        var soBanGhi = 0;
        switch (cauHinh.TenBang)
        {
            case "NhaXe":
                foreach (var nx in khoDuLieu.LayDanhSachNhaXe())
                {
                    goc.AppendChild(TaoNutNhaXe(taiLieu, nx));
                    soBanGhi++;
                }
                break;
            case "TuyenDuong":
                foreach (var td in khoDuLieu.LayDanhSachTuyen())
                {
                    goc.AppendChild(TaoNutTuyen(taiLieu, td));
                    soBanGhi++;
                }
                break;
            case "XeKhach":
                foreach (var xe in khoDuLieu.LayDanhSachXe())
                {
                    var el = taiLieu.CreateElement("XeKhach");
                    ThemPhanTuCon(taiLieu, el, "MaXe", xe.MaXe.ToString(CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "MaNhaXe", xe.MaNhaXe.ToString(CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "TenNhaXe", xe.TenNhaXe);
                    ThemPhanTuCon(taiLieu, el, "BienSo", xe.BienSo);
                    ThemPhanTuCon(taiLieu, el, "LoaiXe", xe.LoaiXe);
                    ThemPhanTuCon(taiLieu, el, "SoGhe", xe.SoGhe.ToString(CultureInfo.InvariantCulture));
                    goc.AppendChild(el);
                    soBanGhi++;
                }
                break;
            case "ChuyenXe":
                foreach (var cx in khoDuLieu.LayDanhSachChuyen())
                {
                    var el = taiLieu.CreateElement("ChuyenXe");
                    ThemPhanTuCon(taiLieu, el, "MaChuyen", cx.MaChuyen.ToString(CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "MaTuyen", cx.MaTuyen.ToString(CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "DiemDi", cx.DiemDi);
                    ThemPhanTuCon(taiLieu, el, "DiemDen", cx.DiemDen);
                    ThemPhanTuCon(taiLieu, el, "MaXe", cx.MaXe.ToString(CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "TenNhaXe", cx.TenNhaXe);
                    ThemPhanTuCon(taiLieu, el, "BienSo", cx.BienSo);
                    ThemPhanTuCon(taiLieu, el, "LoaiXe", cx.LoaiXe);
                    ThemPhanTuCon(taiLieu, el, "SoGhe", cx.SoGhe.ToString(CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "GioKhoiHanh", cx.GioKhoiHanh.ToString("dd/MM/yyyy HH:mm"));
                    ThemPhanTuCon(taiLieu, el, "GioDenDuKien", cx.GioDenDuKien?.ToString("dd/MM/yyyy HH:mm") ?? "");
                    ThemPhanTuCon(taiLieu, el, "GiaCoBan", cx.GiaCoBan.ToString("0.##", CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "TrangThai", cx.TrangThai);
                    goc.AppendChild(el);
                    soBanGhi++;
                }
                break;
            case "VeXe":
                foreach (var ve in khoDuLieu.LayTatCaVe())
                {
                    var el = taiLieu.CreateElement("VeXe");
                    ThemPhanTuCon(taiLieu, el, "MaVe", ve.MaVe.ToString(CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "MaDatCho", ve.MaDatCho);
                    ThemPhanTuCon(taiLieu, el, "MaNhomDatCho", ve.MaNhomDatCho);
                    ThemPhanTuCon(taiLieu, el, "HoTenHanhKhach", ve.HoTenHanhKhach);
                    ThemPhanTuCon(taiLieu, el, "SoDienThoai", ve.SoDienThoai);
                    ThemPhanTuCon(taiLieu, el, "DiemDi", ve.DiemDi);
                    ThemPhanTuCon(taiLieu, el, "DiemDen", ve.DiemDen);
                    ThemPhanTuCon(taiLieu, el, "TenNhaXe", ve.TenNhaXe);
                    ThemPhanTuCon(taiLieu, el, "BienSo", ve.BienSo);
                    ThemPhanTuCon(taiLieu, el, "GioKhoiHanh", ve.GioKhoiHanh.ToString("dd/MM/yyyy HH:mm"));
                    ThemPhanTuCon(taiLieu, el, "MaGhe", ve.MaGhe);
                    ThemPhanTuCon(taiLieu, el, "TenTramDon", ve.TenTramDon);
                    ThemPhanTuCon(taiLieu, el, "TenTramTra", ve.TenTramTra);
                    ThemPhanTuCon(taiLieu, el, "SoTien", ve.SoTien.ToString("0.##", CultureInfo.InvariantCulture));
                    ThemPhanTuCon(taiLieu, el, "TrangThaiThanhToan", ve.TrangThaiThanhToan);
                    ThemPhanTuCon(taiLieu, el, "ThoiGianDat", ve.ThoiGianDat.ToString("dd/MM/yyyy HH:mm"));
                    goc.AppendChild(el);
                    soBanGhi++;
                }
                break;
        }

        lock (khoaGhi)
        {
            KiemTraVaLuuDom(taiLieu, cauHinh);
        }
        return soBanGhi;
    }

    public Dictionary<string, int> XuatTatCaRaXml()
    {
        var ketQua = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var bang in DanhMucBang)
            ketQua[bang.TenBang] = XuatBangRaXml(bang.TenBang);
        return ketQua;
    }

    public List<ThongTinTepXml> LayTrangThaiCacTepXml()
    {
        var ketQua = new List<ThongTinTepXml>();
        foreach (var bang in DanhMucBang)
        {
            var duongDanXml = Path.Combine(thuMucXmlDb, bang.TenTepXml);
            var duongDanXsd = Path.Combine(thuMucSchemas, bang.TenTepSchema);
            var info = new ThongTinTepXml
            {
                TenBang = bang.TenBang,
                TieuDe = bang.TieuDe,
                TenTep = bang.TenTepXml,
                TenSchema = bang.TenTepSchema,
                DaTonTai = File.Exists(duongDanXml),
                HoTroSuaDom = bang.HoTroSuaDom,
                HoTroDongBoSql = bang.HoTroDongBoSql
            };

            if (info.DaTonTai)
            {
                var fileInfo = new FileInfo(duongDanXml);
                info.KichThuocBytes = fileInfo.Length;
                info.CapNhatLuc = fileInfo.LastWriteTime;
                var kiemTra = KiemTraXml.KiemTraTepChiTiet(duongDanXml, duongDanXsd, bang.TenTepXml, bang.TenTepSchema);
                info.HopLeXsd = kiemTra.HopLe;
                info.ThongBaoLoi = kiemTra.HopLe
                    ? "Hợp lệ XSD"
                    : string.Join("; ", kiemTra.DanhSachLoi.Select(l => l.NoiDung));

                try
                {
                    var doc = XDocument.Load(duongDanXml);
                    info.SoBanGhi = doc.Root?.Elements(bang.TenTheCon).Count() ?? 0;
                }
                catch
                {
                    info.SoBanGhi = 0;
                }
            }
            ketQua.Add(info);
        }
        return ketQua;
    }

    public string DocNoiDungTepXml(string tenBang)
    {
        var duongDan = LayDuongDanTepXml(tenBang);
        return File.Exists(duongDan) ? File.ReadAllText(duongDan) : "";
    }

    public List<NhaXe> DocDanhSachNhaXeTuXml()
    {
        var cauHinh = LayCauHinhBang("NhaXe");
        var duongDanXml = Path.Combine(thuMucXmlDb, cauHinh.TenTepXml);
        if (!File.Exists(duongDanXml)) return new List<NhaXe>();

        var taiLieu = KiemTraXml.DocVaKiemTra(duongDanXml, Path.Combine(thuMucSchemas, cauHinh.TenTepSchema));
        return taiLieu.Root!.Elements("NhaXe").Select(el => new NhaXe
        {
            MaNhaXe = (int?)el.Element("MaNhaXe") ?? 0,
            TenNhaXe = (string?)el.Element("TenNhaXe") ?? "",
            SoDienThoai = (string?)el.Element("SoDienThoai") ?? "",
            MoTa = (string?)el.Element("MoTa") ?? "",
            DangHopTac = (bool?)el.Element("DangHopTac") ?? true
        }).ToList();
    }

    public List<TuyenDuong> DocDanhSachTuyenTuXml()
    {
        var cauHinh = LayCauHinhBang("TuyenDuong");
        var duongDanXml = Path.Combine(thuMucXmlDb, cauHinh.TenTepXml);
        if (!File.Exists(duongDanXml)) return new List<TuyenDuong>();

        var taiLieu = KiemTraXml.DocVaKiemTra(duongDanXml, Path.Combine(thuMucSchemas, cauHinh.TenTepSchema));
        return taiLieu.Root!.Elements("TuyenDuong").Select(el => new TuyenDuong
        {
            MaTuyen = (int?)el.Element("MaTuyen") ?? 0,
            DiemDi = (string?)el.Element("DiemDi") ?? "",
            DiemDen = (string?)el.Element("DiemDen") ?? "",
            QuangDuongKm = (int?)el.Element("QuangDuongKm") ?? 0
        }).ToList();
    }

    public void ThemNhaXeXmlDom(NhaXe nhaXe)
    {
        if (string.IsNullOrWhiteSpace(nhaXe.TenNhaXe))
            throw new ArgumentException("Tên nhà xe không được để trống.");

        var cauHinh = LayCauHinhBang("NhaXe");
        lock (khoaGhi)
        {
            var taiLieu = NapHoacKhoiTaoDom(cauHinh);
            var goc = taiLieu.DocumentElement!;

            var maLonNhat = 0;
            foreach (XmlNode node in goc.SelectNodes("NhaXe/MaNhaXe")!)
            {
                if (int.TryParse(node.InnerText, out var ma) && ma > maLonNhat)
                    maLonNhat = ma;
            }

            nhaXe.MaNhaXe = nhaXe.MaNhaXe > 0 ? nhaXe.MaNhaXe : maLonNhat + 1;
            if (goc.SelectSingleNode($"NhaXe[MaNhaXe='{nhaXe.MaNhaXe}']") is not null)
                throw new InvalidOperationException($"Mã nhà xe #{nhaXe.MaNhaXe} đã tồn tại trong NhaXe.xml.");

            var phanTuMoi = TaoNutNhaXe(taiLieu, nhaXe);
            goc.AppendChild(phanTuMoi);
            CapNhatDauThoiGian(goc, "XmlDOM");
            KiemTraVaLuuDom(taiLieu, cauHinh);
        }
    }

    public void SuaNhaXeXmlDom(NhaXe nhaXe)
    {
        if (nhaXe.MaNhaXe <= 0 || string.IsNullOrWhiteSpace(nhaXe.TenNhaXe))
            throw new ArgumentException("Mã nhà xe và tên nhà xe phải hợp lệ.");

        var cauHinh = LayCauHinhBang("NhaXe");
        lock (khoaGhi)
        {
            var taiLieu = NapHoacKhoiTaoDom(cauHinh);
            var goc = taiLieu.DocumentElement!;
            var nutCu = goc.SelectSingleNode($"NhaXe[MaNhaXe='{nhaXe.MaNhaXe}']")
                ?? throw new InvalidOperationException($"Không tìm thấy nhà xe #{nhaXe.MaNhaXe} trong NhaXe.xml.");

            var nutMoi = TaoNutNhaXe(taiLieu, nhaXe);
            goc.ReplaceChild(nutMoi, nutCu);
            CapNhatDauThoiGian(goc, "XmlDOM");
            KiemTraVaLuuDom(taiLieu, cauHinh);
        }
    }

    public void XoaNhaXeXmlDom(int maNhaXe)
    {
        var cauHinh = LayCauHinhBang("NhaXe");
        lock (khoaGhi)
        {
            var taiLieu = NapHoacKhoiTaoDom(cauHinh);
            var goc = taiLieu.DocumentElement!;
            var nutXoa = goc.SelectSingleNode($"NhaXe[MaNhaXe='{maNhaXe}']")
                ?? throw new InvalidOperationException($"Không tìm thấy nhà xe #{maNhaXe} trong NhaXe.xml.");

            goc.RemoveChild(nutXoa);
            CapNhatDauThoiGian(goc, "XmlDOM");
            KiemTraVaLuuDom(taiLieu, cauHinh);
        }
    }

    public void ThemTuyenXmlDom(TuyenDuong tuyen)
    {
        KiemTraDuLieuTuyen(tuyen);
        var cauHinh = LayCauHinhBang("TuyenDuong");
        lock (khoaGhi)
        {
            var taiLieu = NapHoacKhoiTaoDom(cauHinh);
            var goc = taiLieu.DocumentElement!;

            var maLonNhat = 0;
            foreach (XmlNode node in goc.SelectNodes("TuyenDuong")!)
            {
                var maText = node.SelectSingleNode("MaTuyen")?.InnerText;
                if (int.TryParse(maText, out var ma) && ma > maLonNhat)
                    maLonNhat = ma;
                var di = node.SelectSingleNode("DiemDi")?.InnerText ?? "";
                var den = node.SelectSingleNode("DiemDen")?.InnerText ?? "";
                if (string.Equals(di, tuyen.DiemDi, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(den, tuyen.DiemDen, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Tuyến {tuyen.DiemDi} → {tuyen.DiemDen} đã có trong TuyenDuong.xml.");
            }

            tuyen.MaTuyen = tuyen.MaTuyen > 0 ? tuyen.MaTuyen : maLonNhat + 1;
            var nutMoi = TaoNutTuyen(taiLieu, tuyen);
            goc.AppendChild(nutMoi);
            CapNhatDauThoiGian(goc, "XmlDOM");
            KiemTraVaLuuDom(taiLieu, cauHinh);
        }
    }

    public void SuaTuyenXmlDom(TuyenDuong tuyen)
    {
        if (tuyen.MaTuyen <= 0)
            throw new ArgumentException("Thiếu mã tuyến đường cần sửa.");
        KiemTraDuLieuTuyen(tuyen);

        var cauHinh = LayCauHinhBang("TuyenDuong");
        lock (khoaGhi)
        {
            var taiLieu = NapHoacKhoiTaoDom(cauHinh);
            var goc = taiLieu.DocumentElement!;
            var nutCu = goc.SelectSingleNode($"TuyenDuong[MaTuyen='{tuyen.MaTuyen}']")
                ?? throw new InvalidOperationException($"Không tìm thấy tuyến #{tuyen.MaTuyen} trong TuyenDuong.xml.");

            var nutMoi = TaoNutTuyen(taiLieu, tuyen);
            goc.ReplaceChild(nutMoi, nutCu);
            CapNhatDauThoiGian(goc, "XmlDOM");
            KiemTraVaLuuDom(taiLieu, cauHinh);
        }
    }

    public void XoaTuyenXmlDom(int maTuyen)
    {
        var cauHinh = LayCauHinhBang("TuyenDuong");
        lock (khoaGhi)
        {
            var taiLieu = NapHoacKhoiTaoDom(cauHinh);
            var goc = taiLieu.DocumentElement!;
            var nutXoa = goc.SelectSingleNode($"TuyenDuong[MaTuyen='{maTuyen}']")
                ?? throw new InvalidOperationException($"Không tìm thấy tuyến #{maTuyen} trong TuyenDuong.xml.");

            goc.RemoveChild(nutXoa);
            CapNhatDauThoiGian(goc, "XmlDOM");
            KiemTraVaLuuDom(taiLieu, cauHinh);
        }
    }

    public (int SoThem, int SoCapNhat) DongBoXmlVeSql(string tenBang)
    {
        var cauHinh = LayCauHinhBang(tenBang);
        if (!cauHinh.HoTroDongBoSql)
            throw new InvalidOperationException($"Bảng '{tenBang}' chỉ hỗ trợ xuất từ SQL ra XML để đảm bảo ràng buộc khóa ngoại.");

        var duongDanXml = Path.Combine(thuMucXmlDb, cauHinh.TenTepXml);
        if (!File.Exists(duongDanXml))
            throw new FileNotFoundException($"Chưa có tệp {cauHinh.TenTepXml} để đồng bộ vào SQL.");

        (int SoThem, int SoCapNhat) ketQua = cauHinh.TenBang switch
        {
            "NhaXe" => khoDuLieu.DongBoNhaXeTuXml(DocDanhSachNhaXeTuXml()),
            "TuyenDuong" => khoDuLieu.DongBoTuyenTuXml(DocDanhSachTuyenTuXml()),
            _ => throw new InvalidOperationException("Bảng không hỗ trợ đồng bộ ngược.")
        };

        // Xuất lại XML ngay sau khi đồng bộ SQL để đồng bộ các khóa IDENTITY mới nhất.
        XuatBangRaXml(cauHinh.TenBang);
        return ketQua;
    }

    public List<KetQuaKiemTraXml> KiemTraSucKhoeTatCaXml()
    {
        var ketQua = new List<KetQuaKiemTraXml>
        {
            KiemTraXml.KiemTraTepChiTiet(
                Path.Combine(thuMucGoc, "Xml", "QuyTacGiaVe.xml"),
                Path.Combine(thuMucSchemas, "QuyTacGiaVe.xsd"),
                "Xml/QuyTacGiaVe.xml", "QuyTacGiaVe.xsd"),
            KiemTraXml.KiemTraTepChiTiet(
                Path.Combine(thuMucGoc, "Xml", "SoDoGhe.xml"),
                Path.Combine(thuMucSchemas, "SoDoGhe.xsd"),
                "Xml/SoDoGhe.xml", "SoDoGhe.xsd"),
            KiemTraXml.KiemTraTepChiTiet(
                Path.Combine(thuMucGoc, "Xml", "TinhThanh.xml"),
                Path.Combine(thuMucSchemas, "TinhThanh.xsd"),
                "Xml/TinhThanh.xml", "TinhThanh.xsd")
        };

        foreach (var bang in DanhMucBang)
        {
            var duongDanXml = Path.Combine(thuMucXmlDb, bang.TenTepXml);
            if (!File.Exists(duongDanXml)) continue;
            ketQua.Add(KiemTraXml.KiemTraTepChiTiet(
                duongDanXml,
                Path.Combine(thuMucSchemas, bang.TenTepSchema),
                $"App_Data/XmlDb/{bang.TenTepXml}",
                bang.TenTepSchema));
        }

        var baoCaoXml = Path.Combine(thuMucGoc, "App_Data", "BaoCao", "BaoCaoDuLieu.xml");
        if (File.Exists(baoCaoXml))
        {
            ketQua.Add(KiemTraXml.KiemTraTepChiTiet(
                baoCaoXml,
                Path.Combine(thuMucSchemas, "BaoCao.xsd"),
                "App_Data/BaoCao/BaoCaoDuLieu.xml",
                "BaoCao.xsd"));
        }
        return ketQua;
    }

    public string TaoMauXmlTheoSchema(string tenSchema, bool taoLoi)
    {
        var chuan = DanhMucSchema.FirstOrDefault(s => string.Equals(s, tenSchema, StringComparison.OrdinalIgnoreCase))
            ?? "QuyTacGiaVe";

        if (!taoLoi)
        {
            var tepThat = chuan switch
            {
                "QuyTacGiaVe" => Path.Combine(thuMucGoc, "Xml", "QuyTacGiaVe.xml"),
                "SoDoGhe" => Path.Combine(thuMucGoc, "Xml", "SoDoGhe.xml"),
                "TinhThanh" => Path.Combine(thuMucGoc, "Xml", "TinhThanh.xml"),
                "NhaXeDuLieu" => Path.Combine(thuMucXmlDb, "NhaXe.xml"),
                "TuyenDuongDuLieu" => Path.Combine(thuMucXmlDb, "TuyenDuong.xml"),
                "XeKhachDuLieu" => Path.Combine(thuMucXmlDb, "XeKhach.xml"),
                "ChuyenXeDuLieu" => Path.Combine(thuMucXmlDb, "ChuyenXe.xml"),
                "VeXeDuLieu" => Path.Combine(thuMucXmlDb, "VeXe.xml"),
                "BaoCao" => Path.Combine(thuMucGoc, "App_Data", "BaoCao", "BaoCaoDuLieu.xml"),
                _ => ""
            };
            if (!string.IsNullOrEmpty(tepThat) && File.Exists(tepThat))
                return File.ReadAllText(tepThat);
        }

        return chuan switch
        {
            "QuyTacGiaVe" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <BangQuyTacGiaVe phienBan="1">
                    <QuyTac ma="LOI_ENUM" loai="KhongHopLe" phanTram="chu"/>
                  </BangQuyTacGiaVe>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <BangQuyTacGiaVe phienBan="1">
                    <QuyTac ma="TET" loai="NgayLe" ngay="01-01" phanTram="20"/>
                    <QuyTac ma="DAT_SOM" loai="DatSom" soNgayToiThieu="30" phanTram="-10"/>
                  </BangQuyTacGiaVe>
                  """,
            "SoDoGhe" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachSoDoGhe phienBan="1">
                    <LoaiXe soGhe="0">
                      <Ghe ma="A01" viTri="Dau" phia="CuaSo" gheNam="khong-phai-bool"/>
                    </LoaiXe>
                  </DanhSachSoDoGhe>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachSoDoGhe phienBan="1">
                    <LoaiXe soGhe="8">
                      <Ghe ma="A01" viTri="Dau" phia="CuaSo" gheNam="false"/>
                    </LoaiXe>
                  </DanhSachSoDoGhe>
                  """,
            "TinhThanh" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachTinhThanh>
                    <TinhThanh ma="43"/>
                  </DanhSachTinhThanh>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachTinhThanh phienBan="1">
                    <TinhThanh ma="43" ten="Đà Nẵng"/>
                  </DanhSachTinhThanh>
                  """,
            "NhaXeDuLieu" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachNhaXe ngayXuat="2026-12-10" nguon="Mau">
                    <NhaXe>
                      <MaNhaXe>-5</MaNhaXe>
                      <TenNhaXe></TenNhaXe>
                      <SoDienThoai>0905123456</SoDienThoai>
                      <MoTa>Thiếu tên và mã âm</MoTa>
                      <DangHopTac>co</DangHopTac>
                    </NhaXe>
                  </DanhSachNhaXe>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachNhaXe ngayXuat="10/12/2026" nguon="Mau">
                    <NhaXe>
                      <MaNhaXe>1</MaNhaXe>
                      <TenNhaXe>Nhà xe Miền Trung</TenNhaXe>
                      <SoDienThoai>0905123456</SoDienThoai>
                      <MoTa>Xe giường nằm tuyến Đà Nẵng - Huế</MoTa>
                      <DangHopTac>true</DangHopTac>
                    </NhaXe>
                  </DanhSachNhaXe>
                  """,
            "TuyenDuongDuLieu" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachTuyenDuong ngayXuat="10/12/2026" nguon="Mau">
                    <TuyenDuong>
                      <MaTuyen>1</MaTuyen>
                      <DiemDi>Đà Nẵng</DiemDi>
                      <DiemDen>Huế</DiemDen>
                      <QuangDuongKm>0</QuangDuongKm>
                    </TuyenDuong>
                  </DanhSachTuyenDuong>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachTuyenDuong ngayXuat="10/12/2026" nguon="Mau">
                    <TuyenDuong>
                      <MaTuyen>1</MaTuyen>
                      <DiemDi>Đà Nẵng</DiemDi>
                      <DiemDen>Huế</DiemDen>
                      <QuangDuongKm>95</QuangDuongKm>
                    </TuyenDuong>
                  </DanhSachTuyenDuong>
                  """,
            "XeKhachDuLieu" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachXeKhach ngayXuat="10/12/2026" nguon="Mau">
                    <XeKhach>
                      <MaXe>1</MaXe>
                      <MaNhaXe>1</MaNhaXe>
                      <TenNhaXe>Nhà xe A</TenNhaXe>
                      <BienSo>43B-01234</BienSo>
                      <LoaiXe>Limousine</LoaiXe>
                      <SoGhe>45</SoGhe>
                    </XeKhach>
                  </DanhSachXeKhach>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachXeKhach ngayXuat="10/12/2026" nguon="Mau">
                    <XeKhach>
                      <MaXe>1</MaXe>
                      <MaNhaXe>1</MaNhaXe>
                      <TenNhaXe>Nhà xe A</TenNhaXe>
                      <BienSo>43B-01234</BienSo>
                      <LoaiXe>Limousine</LoaiXe>
                      <SoGhe>16</SoGhe>
                    </XeKhach>
                  </DanhSachXeKhach>
                  """,
            "ChuyenXeDuLieu" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachChuyenXe ngayXuat="10/12/2026" nguon="Mau">
                    <ChuyenXe>
                      <MaChuyen>1</MaChuyen>
                      <MaTuyen>1</MaTuyen>
                      <DiemDi>Đà Nẵng</DiemDi>
                      <DiemDen>Huế</DiemDen>
                      <MaXe>1</MaXe>
                      <TenNhaXe>Nhà xe A</TenNhaXe>
                      <BienSo>43B-01234</BienSo>
                      <LoaiXe>Limousine</LoaiXe>
                      <SoGhe>16</SoGhe>
                      <GioKhoiHanh>11/12/2026 07:00</GioKhoiHanh>
                      <GioDenDuKien>11/12/2026 09:30</GioDenDuKien>
                      <GiaCoBan>-100</GiaCoBan>
                      <TrangThai>HetVe</TrangThai>
                    </ChuyenXe>
                  </DanhSachChuyenXe>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachChuyenXe ngayXuat="10/12/2026" nguon="Mau">
                    <ChuyenXe>
                      <MaChuyen>1</MaChuyen>
                      <MaTuyen>1</MaTuyen>
                      <DiemDi>Đà Nẵng</DiemDi>
                      <DiemDen>Huế</DiemDen>
                      <MaXe>1</MaXe>
                      <TenNhaXe>Nhà xe A</TenNhaXe>
                      <BienSo>43B-01234</BienSo>
                      <LoaiXe>Limousine</LoaiXe>
                      <SoGhe>16</SoGhe>
                      <GioKhoiHanh>11/12/2026 07:00</GioKhoiHanh>
                      <GioDenDuKien>11/12/2026 09:30</GioDenDuKien>
                      <GiaCoBan>150000</GiaCoBan>
                      <TrangThai>MoBan</TrangThai>
                    </ChuyenXe>
                  </DanhSachChuyenXe>
                  """,
            "VeXeDuLieu" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachVeXe ngayXuat="10/12/2026" nguon="Mau">
                    <VeXe>
                      <MaVe>1</MaVe>
                      <MaDatCho>DGV-001</MaDatCho>
                      <MaNhomDatCho>DGV-001</MaNhomDatCho>
                      <HoTenHanhKhach>Nguyễn Văn A</HoTenHanhKhach>
                      <SoDienThoai>0905000111</SoDienThoai>
                      <DiemDi>Đà Nẵng</DiemDi>
                      <DiemDen>Huế</DiemDen>
                      <TenNhaXe>Nhà xe A</TenNhaXe>
                      <BienSo>43B-01234</BienSo>
                      <GioKhoiHanh>11/12/2026 07:00</GioKhoiHanh>
                      <MaGhe>A01</MaGhe>
                      <TenTramDon>Bến xe Đà Nẵng</TenTramDon>
                      <TenTramTra>Bến xe Huế</TenTramTra>
                      <SoTien>-50000</SoTien>
                      <TrangThaiThanhToan>KhongHopLe</TrangThaiThanhToan>
                      <ThoiGianDat>10/12/2026 09:00</ThoiGianDat>
                    </VeXe>
                  </DanhSachVeXe>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <DanhSachVeXe ngayXuat="10/12/2026" nguon="Mau">
                    <VeXe>
                      <MaVe>1</MaVe>
                      <MaDatCho>DGV-001</MaDatCho>
                      <MaNhomDatCho>DGV-001</MaNhomDatCho>
                      <HoTenHanhKhach>Nguyễn Văn A</HoTenHanhKhach>
                      <SoDienThoai>0905000111</SoDienThoai>
                      <DiemDi>Đà Nẵng</DiemDi>
                      <DiemDen>Huế</DiemDen>
                      <TenNhaXe>Nhà xe A</TenNhaXe>
                      <BienSo>43B-01234</BienSo>
                      <GioKhoiHanh>11/12/2026 07:00</GioKhoiHanh>
                      <MaGhe>A01</MaGhe>
                      <TenTramDon>Bến xe Đà Nẵng</TenTramDon>
                      <TenTramTra>Bến xe Huế</TenTramTra>
                      <SoTien>150000</SoTien>
                      <TrangThaiThanhToan>DaThanhToan</TrangThaiThanhToan>
                      <ThoiGianDat>10/12/2026 09:00</ThoiGianDat>
                    </VeXe>
                  </DanhSachVeXe>
                  """,
            "ThongTinVe" => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <ThongTinVe>
                    <MaDatCho></MaDatCho>
                    <HoTen>Nguyễn Văn A</HoTen>
                    <TrangThai>TrangThaiLa</TrangThai>
                  </ThongTinVe>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <ThongTinVe>
                    <MaDatCho>DGV-MAU00001</MaDatCho>
                    <HoTen>Nguyễn Văn A</HoTen>
                    <SoDienThoai>0900000000</SoDienThoai>
                    <DiemDi>Huế</DiemDi>
                    <DiemDen>Đà Nẵng</DiemDen>
                    <NhaXe>Nhà xe Miền Trung</NhaXe>
                    <BienSo>43B-12345</BienSo>
                    <MaNhomDatCho>DGV-MAU00001</MaNhomDatCho>
                    <GioKhoiHanh>11/12/2026 07:00</GioKhoiHanh>
                    <GioDenDuKien>11/12/2026 09:10</GioDenDuKien>
                    <Ghe>A01</Ghe>
                    <DiemDon>Bến xe phía Nam Huế</DiemDon>
                    <DiaChiDon>An Tây, Huế</DiaChiDon>
                    <DiemTra>Bến xe Trung tâm Đà Nẵng</DiemTra>
                    <DiaChiTra>Tôn Đức Thắng, Đà Nẵng</DiaChiTra>
                    <GhiChu>Có mặt trước 15 phút</GhiChu>
                    <SoTien>150.000</SoTien>
                    <TrangThai>DaThanhToan</TrangThai>
                  </ThongTinVe>
                  """,
            _ => taoLoi
                ? """
                  <?xml version="1.0" encoding="utf-8"?>
                  <BaoCao loai="khonghop" thang="12/2026" ngayTao="10/12/2026">
                    <TongVe>-2</TongVe>
                    <TongDoanhThu>0</TongDoanhThu>
                    <DanhSachTuyen/>
                  </BaoCao>
                  """
                : """
                  <?xml version="1.0" encoding="utf-8"?>
                  <BaoCao loai="doanhthu" thang="12/2026" ngayTao="10/12/2026 09:00">
                    <TongVe>12</TongVe>
                    <TongDoanhThu>1.800.000</TongDoanhThu>
                    <DanhSachTuyen>
                      <Tuyen>
                        <TenTuyen>Huế → Đà Nẵng</TenTuyen>
                        <SoVe>12</SoVe>
                        <DoanhThu>1.800.000</DoanhThu>
                      </Tuyen>
                    </DanhSachTuyen>
                  </BaoCao>
                  """
        };
    }

    public string TaoRssChuyenXeXml(string baseUrl)
    {
        var chuyenMoBan = khoDuLieu.TimChuyen(null, null, null).Take(20).ToList();
        var thoiDiem = DateTime.Now;
        var items = chuyenMoBan.Select(c =>
        {
            var (giaSau, cacQuyTac) = giaVeXml.TinhGiaChiTiet(c, thoiDiem);
            var moTaQuyTac = cacQuyTac.Count == 0
                ? "Giá chuẩn"
                : "Áp dụng: " + string.Join(", ", cacQuyTac.Select(q => $"{q.MaQuyTac} ({q.PhanTram:+0.##;-0.##;0}%)"));
            var linkChuyen = $"{baseUrl.TrimEnd('/')}/KhachHang/ChonGhe/{c.MaChuyen}";
            return new XElement("item",
                new XElement("title", $"{c.DiemDi} → {c.DiemDen} | {c.GioKhoiHanh:dd/MM/yyyy HH:mm} | {giaSau:N0} đ"),
                new XElement("link", linkChuyen),
                new XElement("guid", new XAttribute("isPermaLink", "true"), linkChuyen),
                new XElement("category", $"{c.DiemDi} - {c.DiemDen}"),
                new XElement("pubDate", c.GioKhoiHanh.ToUniversalTime().ToString("R", CultureInfo.InvariantCulture)),
                new XElement("description",
                    $"Nhà xe {c.TenNhaXe} ({c.LoaiXe} - {c.BienSo}, {c.SoGhe} ghế). Giá gốc {c.GiaCoBan:N0} đ, giá hiện tại {giaSau:N0} đ ({moTaQuyTac})."));
        });

        var rss = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("rss",
                new XAttribute("version", "2.0"),
                new XElement("channel",
                    new XElement("title", "DGVeRe — Lịch chuyến xe khách mở bán (RSS 2.0)"),
                    new XElement("link", $"{baseUrl.TrimEnd('/')}/KhachHang/TimChuyenXe"),
                    new XElement("description", "Nguồn cấp RSS 2.0 cập nhật tự động các chuyến xe liên tỉnh đang mở bán và giá vé áp dụng quy tắc XML."),
                    new XElement("language", "vi-VN"),
                    new XElement("lastBuildDate", DateTime.UtcNow.ToString("R", CultureInfo.InvariantCulture)),
                    items)));

        using var boGhiChuoi = new StringWriter();
        using (var boGhiXml = XmlWriter.Create(boGhiChuoi, new XmlWriterSettings { Indent = true }))
            rss.Save(boGhiXml);
        return boGhiChuoi.ToString();
    }

    private void KiemTraDuLieuTuyen(TuyenDuong tuyen)
    {
        if (!tinhThanhXml.LaTinhHopLe(tuyen.DiemDi) || !tinhThanhXml.LaTinhHopLe(tuyen.DiemDen) ||
            string.Equals(tuyen.DiemDi, tuyen.DiemDen, StringComparison.OrdinalIgnoreCase) ||
            tuyen.QuangDuongKm <= 0)
            throw new ArgumentException("Điểm đi/đến phải nằm trong TinhThanh.xml, khác nhau và quãng đường > 0 km.");
    }

    private XmlDocument NapHoacKhoiTaoDom(CauHinhBangXml cauHinh)
    {
        var duongDanXml = Path.Combine(thuMucXmlDb, cauHinh.TenTepXml);
        var taiLieu = new XmlDocument { XmlResolver = null };
        if (File.Exists(duongDanXml))
        {
            using var boDoc = XmlReader.Create(duongDanXml, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            });
            taiLieu.Load(boDoc);
            return taiLieu;
        }

        taiLieu.AppendChild(taiLieu.CreateXmlDeclaration("1.0", "utf-8", null));
        var goc = taiLieu.CreateElement(cauHinh.TenTheGoc);
        CapNhatDauThoiGian(goc, "XmlDOM");
        taiLieu.AppendChild(goc);
        return taiLieu;
    }

    private void KiemTraVaLuuDom(XmlDocument taiLieu, CauHinhBangXml cauHinh)
    {
        using var boGhiChuoi = new StringWriter();
        using (var boGhiXml = XmlWriter.Create(boGhiChuoi, new XmlWriterSettings { Indent = true }))
            taiLieu.Save(boGhiXml);

        var duongDanXsd = Path.Combine(thuMucSchemas, cauHinh.TenTepSchema);
        var ketQua = KiemTraXml.KiemTraChiTiet(
            boGhiChuoi.ToString(), duongDanXsd, cauHinh.TenTepXml, cauHinh.TenTepSchema);
        if (!ketQua.HopLe)
            throw new InvalidDataException(string.Join(" | ", ketQua.DanhSachLoi.Select(l => l.NoiDung)));

        var duongDanXml = Path.Combine(thuMucXmlDb, cauHinh.TenTepXml);
        using var boGhiTep = XmlWriter.Create(duongDanXml, new XmlWriterSettings
        {
            Indent = true,
            Encoding = new UTF8Encoding(false)
        });
        taiLieu.Save(boGhiTep);
    }

    private static void CapNhatDauThoiGian(XmlElement goc, string nguon)
    {
        goc.SetAttribute("ngayXuat", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
        goc.SetAttribute("nguon", nguon);
    }

    private static XmlElement TaoNutNhaXe(XmlDocument taiLieu, NhaXe nx)
    {
        var el = taiLieu.CreateElement("NhaXe");
        ThemPhanTuCon(taiLieu, el, "MaNhaXe", nx.MaNhaXe.ToString(CultureInfo.InvariantCulture));
        ThemPhanTuCon(taiLieu, el, "TenNhaXe", nx.TenNhaXe.Trim());
        ThemPhanTuCon(taiLieu, el, "SoDienThoai", (nx.SoDienThoai ?? "").Trim());
        ThemPhanTuCon(taiLieu, el, "MoTa", (nx.MoTa ?? "").Trim());
        ThemPhanTuCon(taiLieu, el, "DangHopTac", nx.DangHopTac ? "true" : "false");
        return el;
    }

    private static XmlElement TaoNutTuyen(XmlDocument taiLieu, TuyenDuong td)
    {
        var el = taiLieu.CreateElement("TuyenDuong");
        ThemPhanTuCon(taiLieu, el, "MaTuyen", td.MaTuyen.ToString(CultureInfo.InvariantCulture));
        ThemPhanTuCon(taiLieu, el, "DiemDi", td.DiemDi.Trim());
        ThemPhanTuCon(taiLieu, el, "DiemDen", td.DiemDen.Trim());
        ThemPhanTuCon(taiLieu, el, "QuangDuongKm", td.QuangDuongKm.ToString(CultureInfo.InvariantCulture));
        return el;
    }

    private static void ThemPhanTuCon(XmlDocument taiLieu, XmlElement cha, string ten, string giaTri)
    {
        var con = taiLieu.CreateElement(ten);
        con.InnerText = giaTri ?? "";
        cha.AppendChild(con);
    }
}
