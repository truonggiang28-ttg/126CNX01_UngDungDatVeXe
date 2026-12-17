using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using DGVeRe.Models;

namespace DGVeRe.Services;

public sealed class GiaVeXml
{
    private readonly string tepQuyTac;
    private readonly string tepXsd;
    private readonly object khoaGhi = new();

    public GiaVeXml(IWebHostEnvironment moiTruong)
    {
        tepQuyTac = Path.Combine(moiTruong.ContentRootPath, "Xml", "QuyTacGiaVe.xml");
        tepXsd = Path.Combine(moiTruong.ContentRootPath, "Xml", "Schemas", "QuyTacGiaVe.xsd");
    }

    /// <summary>Doc moi lan tu XML de thay doi quy tac khong can sua Controller.</summary>
    public decimal TinhGia(ChuyenXe chuyen, DateTime thoiDiemDat) =>
        TinhGiaChiTiet(chuyen, thoiDiemDat).GiaCuoi;

    public (decimal GiaCuoi, List<ChiTietApDungGia> CacQuyTacApDung) TinhGiaChiTiet(
        ChuyenXe chuyen,
        DateTime thoiDiemDat)
    {
        var taiLieu = KiemTraXml.DocVaKiemTra(tepQuyTac, tepXsd);
        var soTien = chuyen.GiaCoBan;
        var thoiGianConLai = chuyen.GioKhoiHanh - thoiDiemDat;
        var cacQuyTac = new List<ChiTietApDungGia>();

        foreach (var quyTac in taiLieu.Descendants("QuyTac"))
        {
            var ma = (string?)quyTac.Attribute("ma") ?? "";
            var loai = (string?)quyTac.Attribute("loai") ?? "";
            var phanTram = (decimal?)quyTac.Attribute("phanTram") ?? 0;
            var hopLe = loai switch
            {
                "NgayLe" => (string?)quyTac.Attribute("ngay") ==
                    chuyen.GioKhoiHanh.ToString("MM-dd", CultureInfo.InvariantCulture),
                "DatSom" => thoiGianConLai.TotalDays >= (int?)quyTac.Attribute("soNgayToiThieu"),
                "GioChot" => thoiGianConLai.TotalHours >= 0 &&
                    thoiGianConLai.TotalHours <= (int?)quyTac.Attribute("soGioToiDa"),
                _ => false
            };
            if (hopLe)
            {
                soTien *= 1 + phanTram / 100m;
                cacQuyTac.Add(new ChiTietApDungGia
                {
                    MaQuyTac = ma,
                    Loai = loai,
                    PhanTram = phanTram,
                    GiaSauKhiApDung = Math.Max(0, Math.Round(soTien, 0, MidpointRounding.AwayFromZero))
                });
            }
        }

        var giaCuoi = Math.Max(0, Math.Round(soTien, 0, MidpointRounding.AwayFromZero));
        return (giaCuoi, cacQuyTac);
    }

    public List<QuyTacGiaVeModel> LayDanhSachQuyTac()
    {
        lock (khoaGhi)
        {
            var taiLieu = KiemTraXml.DocVaKiemTra(tepQuyTac, tepXsd);
            return taiLieu.Descendants("QuyTac").Select(q => new QuyTacGiaVeModel
            {
                Ma = (string?)q.Attribute("ma") ?? "",
                Loai = (string?)q.Attribute("loai") ?? "NgayLe",
                Ngay = (string?)q.Attribute("ngay"),
                SoNgayToiThieu = (int?)q.Attribute("soNgayToiThieu"),
                SoGioToiDa = (int?)q.Attribute("soGioToiDa"),
                PhanTram = (decimal?)q.Attribute("phanTram") ?? 0
            }).ToList();
        }
    }

    public string DocNoiDungXml()
    {
        lock (khoaGhi)
            return File.Exists(tepQuyTac) ? File.ReadAllText(tepQuyTac) : "";
    }

    public void ThemQuyTac(QuyTacGiaVeModel model)
    {
        ChuanHoaVaKiemTraModel(model);
        lock (khoaGhi)
        {
            var taiLieu = NapXmlDom();
            var goc = taiLieu.DocumentElement
                ?? throw new InvalidDataException("Thiếu thẻ gốc BangQuyTacGiaVe.");
            var tonTai = goc.SelectSingleNode($"QuyTac[@ma='{model.Ma}']");
            if (tonTai is not null)
                throw new InvalidOperationException($"Mã quy tắc '{model.Ma}' đã tồn tại trong QuyTacGiaVe.xml.");

            var phanTuMoi = TaoPhanTuQuyTac(taiLieu, model);
            goc.AppendChild(phanTuMoi);
            KiemTraVaLuuDom(taiLieu);
        }
    }

    public void SuaQuyTac(string maCu, QuyTacGiaVeModel model)
    {
        if (string.IsNullOrWhiteSpace(maCu))
            throw new ArgumentException("Thiếu mã quy tắc cần sửa.");
        ChuanHoaVaKiemTraModel(model);
        maCu = maCu.Trim().ToUpperInvariant();

        lock (khoaGhi)
        {
            var taiLieu = NapXmlDom();
            var goc = taiLieu.DocumentElement
                ?? throw new InvalidDataException("Thiếu thẻ gốc BangQuyTacGiaVe.");
            var nutCu = goc.SelectSingleNode($"QuyTac[@ma='{maCu}']")
                ?? throw new InvalidOperationException($"Không tìm thấy quy tắc '{maCu}' để sửa.");

            if (!string.Equals(maCu, model.Ma, StringComparison.OrdinalIgnoreCase) &&
                goc.SelectSingleNode($"QuyTac[@ma='{model.Ma}']") is not null)
                throw new InvalidOperationException($"Mã quy tắc '{model.Ma}' đã tồn tại.");

            var nutMoi = TaoPhanTuQuyTac(taiLieu, model);
            goc.ReplaceChild(nutMoi, nutCu);
            KiemTraVaLuuDom(taiLieu);
        }
    }

    public void XoaQuyTac(string ma)
    {
        if (string.IsNullOrWhiteSpace(ma))
            throw new ArgumentException("Thiếu mã quy tắc cần xóa.");
        ma = ma.Trim().ToUpperInvariant();

        lock (khoaGhi)
        {
            var taiLieu = NapXmlDom();
            var goc = taiLieu.DocumentElement
                ?? throw new InvalidDataException("Thiếu thẻ gốc BangQuyTacGiaVe.");
            var danhSach = goc.SelectNodes("QuyTac");
            if (danhSach is null || danhSach.Count <= 1)
                throw new InvalidOperationException("Theo lược đồ QuyTacGiaVe.xsd, phải giữ lại ít nhất 1 quy tắc giá vé.");

            var nutCanXoa = goc.SelectSingleNode($"QuyTac[@ma='{ma}']")
                ?? throw new InvalidOperationException($"Không tìm thấy quy tắc '{ma}' để xóa.");
            goc.RemoveChild(nutCanXoa);
            KiemTraVaLuuDom(taiLieu);
        }
    }

    private XmlDocument NapXmlDom()
    {
        var taiLieu = new XmlDocument { XmlResolver = null };
        using var boDoc = XmlReader.Create(tepQuyTac, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });
        taiLieu.Load(boDoc);
        return taiLieu;
    }

    private void KiemTraVaLuuDom(XmlDocument taiLieu)
    {
        using var boGhiChuoi = new StringWriter();
        using (var boGhiXml = XmlWriter.Create(boGhiChuoi, new XmlWriterSettings { Indent = true }))
            taiLieu.Save(boGhiXml);

        var ketQua = KiemTraXml.KiemTraChiTiet(
            boGhiChuoi.ToString(), tepXsd, "QuyTacGiaVe.xml", "QuyTacGiaVe.xsd");
        if (!ketQua.HopLe)
            throw new InvalidDataException(string.Join(" | ", ketQua.DanhSachLoi.Select(l => l.NoiDung)));

        using var boGhiTep = XmlWriter.Create(tepQuyTac, new XmlWriterSettings
        {
            Indent = true,
            Encoding = new System.Text.UTF8Encoding(false)
        });
        taiLieu.Save(boGhiTep);
    }

    private static XmlElement TaoPhanTuQuyTac(XmlDocument taiLieu, QuyTacGiaVeModel model)
    {
        var phanTu = taiLieu.CreateElement("QuyTac");
        phanTu.SetAttribute("ma", model.Ma);
        phanTu.SetAttribute("loai", model.Loai);
        switch (model.Loai)
        {
            case "NgayLe":
                phanTu.SetAttribute("ngay", model.Ngay!);
                break;
            case "DatSom":
                phanTu.SetAttribute("soNgayToiThieu", model.SoNgayToiThieu!.Value.ToString(CultureInfo.InvariantCulture));
                break;
            case "GioChot":
                phanTu.SetAttribute("soGioToiDa", model.SoGioToiDa!.Value.ToString(CultureInfo.InvariantCulture));
                break;
        }
        phanTu.SetAttribute("phanTram", model.PhanTram.ToString("0.##", CultureInfo.InvariantCulture));
        return phanTu;
    }

    private static void ChuanHoaVaKiemTraModel(QuyTacGiaVeModel model)
    {
        model.Ma = (model.Ma ?? "").Trim().ToUpperInvariant();
        model.Loai = (model.Loai ?? "").Trim();
        model.Ngay = string.IsNullOrWhiteSpace(model.Ngay) ? null : model.Ngay.Trim();

        if (!Regex.IsMatch(model.Ma, "^[A-Z0-9_-]{2,30}$"))
            throw new ArgumentException("Mã quy tắc chỉ gồm chữ in hoa, số, dấu _ hoặc - (2–30 ký tự).");

        if (model.PhanTram is < -90 or > 300)
            throw new ArgumentException("Phần trăm điều chỉnh phải nằm trong khoảng -90% đến +300%.");

        switch (model.Loai)
        {
            case "NgayLe":
                if (model.Ngay is null || !Regex.IsMatch(model.Ngay, "^(0[1-9]|1[0-2])-(0[1-9]|[12][0-9]|3[01])$"))
                    throw new ArgumentException("Ngày lễ phải đúng định dạng MM-dd (ví dụ: 01-01, 04-30, 09-02).");
                model.SoNgayToiThieu = null;
                model.SoGioToiDa = null;
                break;
            case "DatSom":
                if (model.SoNgayToiThieu is null or < 0 or > 365)
                    throw new ArgumentException("Số ngày đặt sớm tối thiểu phải từ 0 đến 365.");
                model.Ngay = null;
                model.SoGioToiDa = null;
                break;
            case "GioChot":
                if (model.SoGioToiDa is null or < 0 or > 720)
                    throw new ArgumentException("Số giờ chót tối đa phải từ 0 đến 720.");
                model.Ngay = null;
                model.SoNgayToiThieu = null;
                break;
            default:
                throw new ArgumentException("Loại quy tắc chỉ hỗ trợ: NgayLe, DatSom hoặc GioChot.");
        }
    }
}
