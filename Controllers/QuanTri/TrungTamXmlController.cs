using DGVeRe.Models;
using DGVeRe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DGVeRe.Controllers.QuanTri;

[Authorize(Roles = "QuanTri")]
public sealed class TrungTamXmlController : Controller
{
    private static readonly HashSet<string> BangHoTroXslt = new(StringComparer.OrdinalIgnoreCase)
    {
        "NhaXe", "TuyenDuong", "ChuyenXe", "VeXe"
    };

    private readonly DongBoXmlSql dongBoXml;
    private readonly GiaVeXml giaVeXml;
    private readonly GiaoDienXml giaoDienXml;
    private readonly TinhThanhXml tinhThanhXml;

    public TrungTamXmlController(
        DongBoXmlSql dongBoXml,
        GiaVeXml giaVeXml,
        GiaoDienXml giaoDienXml,
        TinhThanhXml tinhThanhXml)
    {
        this.dongBoXml = dongBoXml;
        this.giaVeXml = giaVeXml;
        this.giaoDienXml = giaoDienXml;
        this.tinhThanhXml = tinhThanhXml;
    }

    [HttpGet]
    public IActionResult DuLieuXml(string bang = "NhaXe", int? sua = null)
    {
        var chuanBang = ChuanHoaTenBang(bang);
        var vm = new DuLieuXmlViewModel
        {
            BangDangChon = chuanBang,
            CacTep = dongBoXml.LayTrangThaiCacTepXml(),
            DanhSachNhaXeXml = dongBoXml.DocDanhSachNhaXeTuXml(),
            DanhSachTuyenXml = dongBoXml.DocDanhSachTuyenTuXml(),
            DanhSachTinh = tinhThanhXml.LayDanhSachTinh(),
            NoiDungXmlTho = dongBoXml.DocNoiDungTepXml(chuanBang)
        };

        if (sua.HasValue)
        {
            if (chuanBang == "NhaXe")
                vm.NhaXeDangSua = vm.DanhSachNhaXeXml.FirstOrDefault(x => x.MaNhaXe == sua.Value);
            else if (chuanBang == "TuyenDuong")
                vm.TuyenDangSua = vm.DanhSachTuyenXml.FirstOrDefault(x => x.MaTuyen == sua.Value);
        }

        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult XuatSqlRaXml(string? bang)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(bang) || string.Equals(bang, "TatCa", StringComparison.OrdinalIgnoreCase))
            {
                var ketQua = dongBoXml.XuatTatCaRaXml();
                var tong = ketQua.Values.Sum();
                TempData["ThongBao"] = $"Đã xuất toàn bộ {ketQua.Count} bảng SQL Server ra tệp XML hợp lệ XSD (tổng {tong} bản ghi).";
                return RedirectToAction(nameof(DuLieuXml));
            }

            var chuanBang = ChuanHoaTenBang(bang);
            var soBanGhi = dongBoXml.XuatBangRaXml(chuanBang);
            TempData["ThongBao"] = $"Đã xuất {soBanGhi} bản ghi từ SQL Server ra App_Data/XmlDb/{chuanBang}.xml và kiểm tra XSD thành công.";
            return RedirectToAction(nameof(DuLieuXml), new { bang = chuanBang });
        }
        catch (Exception loi)
        {
            TempData["ThongBao"] = $"Lỗi xuất XML: {loi.Message}";
            return RedirectToAction(nameof(DuLieuXml));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuNhaXeXmlDom(NhaXe nhaXe, bool laCapNhat)
    {
        try
        {
            if (laCapNhat)
            {
                dongBoXml.SuaNhaXeXmlDom(nhaXe);
                TempData["ThongBao"] = $"Đã sửa nhà xe #{nhaXe.MaNhaXe} trực tiếp trong NhaXe.xml bằng XML DOM (ReplaceChild) và đạt chuẩn XSD.";
            }
            else
            {
                dongBoXml.ThemNhaXeXmlDom(nhaXe);
                TempData["ThongBao"] = $"Đã thêm nhà xe #{nhaXe.MaNhaXe} vào NhaXe.xml bằng XML DOM (AppendChild) và đạt chuẩn XSD.";
            }
        }
        catch (Exception loi)
        {
            TempData["ThongBao"] = $"Không thể lưu vào NhaXe.xml: {loi.Message}";
        }
        return RedirectToAction(nameof(DuLieuXml), new { bang = "NhaXe" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult XoaNhaXeXmlDom(int maNhaXe)
    {
        try
        {
            dongBoXml.XoaNhaXeXmlDom(maNhaXe);
            TempData["ThongBao"] = $"Đã xóa node nhà xe #{maNhaXe} khỏi NhaXe.xml bằng XML DOM (RemoveChild).";
        }
        catch (Exception loi)
        {
            TempData["ThongBao"] = $"Không thể xóa khỏi NhaXe.xml: {loi.Message}";
        }
        return RedirectToAction(nameof(DuLieuXml), new { bang = "NhaXe" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuTuyenXmlDom(TuyenDuong tuyen, bool laCapNhat)
    {
        try
        {
            if (laCapNhat)
            {
                dongBoXml.SuaTuyenXmlDom(tuyen);
                TempData["ThongBao"] = $"Đã sửa tuyến #{tuyen.MaTuyen} trong TuyenDuong.xml bằng XML DOM và đạt chuẩn XSD.";
            }
            else
            {
                dongBoXml.ThemTuyenXmlDom(tuyen);
                TempData["ThongBao"] = $"Đã thêm tuyến #{tuyen.MaTuyen} vào TuyenDuong.xml bằng XML DOM và đạt chuẩn XSD.";
            }
        }
        catch (Exception loi)
        {
            TempData["ThongBao"] = $"Không thể lưu vào TuyenDuong.xml: {loi.Message}";
        }
        return RedirectToAction(nameof(DuLieuXml), new { bang = "TuyenDuong" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult XoaTuyenXmlDom(int maTuyen)
    {
        try
        {
            dongBoXml.XoaTuyenXmlDom(maTuyen);
            TempData["ThongBao"] = $"Đã xóa tuyến #{maTuyen} khỏi TuyenDuong.xml bằng XML DOM.";
        }
        catch (Exception loi)
        {
            TempData["ThongBao"] = $"Không thể xóa khỏi TuyenDuong.xml: {loi.Message}";
        }
        return RedirectToAction(nameof(DuLieuXml), new { bang = "TuyenDuong" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DongBoVeSql(string bang)
    {
        var chuanBang = ChuanHoaTenBang(bang);
        try
        {
            var (soThem, soCapNhat) = dongBoXml.DongBoXmlVeSql(chuanBang);
            TempData["ThongBao"] = $"Đồng bộ {chuanBang}.xml → SQL Server hoàn tất: thêm mới {soThem}, cập nhật {soCapNhat} bản ghi.";
        }
        catch (Exception loi)
        {
            TempData["ThongBao"] = $"Lỗi đồng bộ XML → SQL: {loi.Message}";
        }
        return RedirectToAction(nameof(DuLieuXml), new { bang = chuanBang });
    }

    [HttpGet]
    public IActionResult TaiXml(string bang, bool taiXuong = false)
    {
        var cauHinh = dongBoXml.LayCauHinhBang(ChuanHoaTenBang(bang));
        var duongDan = dongBoXml.LayDuongDanTepXml(cauHinh.TenBang);
        if (!System.IO.File.Exists(duongDan))
            dongBoXml.XuatBangRaXml(cauHinh.TenBang);

        var noiDung = System.IO.File.ReadAllText(duongDan);
        if (taiXuong)
            return File(System.Text.Encoding.UTF8.GetBytes(noiDung), "application/xml; charset=utf-8", cauHinh.TenTepXml);
        return Content(noiDung, "application/xml; charset=utf-8");
    }

    [HttpGet]
    public IActionResult QuyTacGiaVe(string? sua = null)
    {
        var danhSach = giaVeXml.LayDanhSachQuyTac();
        ViewBag.NoiDungXml = giaVeXml.DocNoiDungXml();
        ViewBag.DangSua = string.IsNullOrWhiteSpace(sua)
            ? null
            : danhSach.FirstOrDefault(q => string.Equals(q.Ma, sua.Trim(), StringComparison.OrdinalIgnoreCase));
        return View(danhSach);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuQuyTacGia(QuyTacGiaVeModel model, string? maCu)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(maCu))
            {
                giaVeXml.ThemQuyTac(model);
                TempData["ThongBao"] = $"Đã thêm quy tắc '{model.Ma}' vào Xml/QuyTacGiaVe.xml bằng XML DOM.";
            }
            else
            {
                giaVeXml.SuaQuyTac(maCu, model);
                TempData["ThongBao"] = $"Đã cập nhật quy tắc '{model.Ma}' trong Xml/QuyTacGiaVe.xml bằng XML DOM.";
            }
        }
        catch (Exception loi)
        {
            TempData["ThongBao"] = $"Lỗi thao tác QuyTacGiaVe.xml: {loi.Message}";
        }
        return RedirectToAction(nameof(QuyTacGiaVe));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult XoaQuyTacGia(string ma)
    {
        try
        {
            giaVeXml.XoaQuyTac(ma);
            TempData["ThongBao"] = $"Đã xóa quy tắc '{ma}' khỏi Xml/QuyTacGiaVe.xml bằng XML DOM.";
        }
        catch (Exception loi)
        {
            TempData["ThongBao"] = $"Không thể xóa quy tắc: {loi.Message}";
        }
        return RedirectToAction(nameof(QuyTacGiaVe));
    }

    [HttpGet]
    public IActionResult TimKiemXslt(string bang = "NhaXe", string tuKhoa = "", string trangThai = "")
    {
        var chuanBang = BangHoTroXslt.Contains(bang) ? dongBoXml.LayCauHinhBang(bang).TenBang : "NhaXe";
        var cauHinh = dongBoXml.LayCauHinhBang(chuanBang);
        var duongDanXml = dongBoXml.LayDuongDanTepXml(chuanBang);
        if (!System.IO.File.Exists(duongDanXml))
            dongBoXml.XuatBangRaXml(chuanBang);

        var html = giaoDienXml.TimKiemXslt(duongDanXml, cauHinh.TenTepXslt, tuKhoa, trangThai);
        return View(new TimKiemXsltViewModel
        {
            BangDangChon = chuanBang,
            TuKhoa = tuKhoa ?? "",
            TrangThai = trangThai ?? "",
            KetQuaHtml = html,
            TenTepXml = cauHinh.TenTepXml,
            TenTepXslt = cauHinh.TenTepXslt
        });
    }

    [HttpGet]
    public IActionResult XemTrinhDuyetXslt(string bang = "NhaXe", string tuKhoa = "", string trangThai = "")
    {
        var chuanBang = BangHoTroXslt.Contains(bang) ? dongBoXml.LayCauHinhBang(bang).TenBang : "NhaXe";
        var cauHinh = dongBoXml.LayCauHinhBang(chuanBang);
        var duongDanXml = dongBoXml.LayDuongDanTepXml(chuanBang);
        if (!System.IO.File.Exists(duongDanXml))
            dongBoXml.XuatBangRaXml(chuanBang);

        var ketQuaHtml = giaoDienXml.TimKiemXslt(duongDanXml, cauHinh.TenTepXslt, tuKhoa, trangThai);
        var trangHtml = $$"""
            <!doctype html>
            <html lang="vi">
            <head>
              <meta charset="utf-8"/>
              <meta name="viewport" content="width=device-width, initial-scale=1"/>
              <title>Hiển thị XSLT · {{cauHinh.TieuDe}} · DGVeRe</title>
              <style>
                body { font-family: "Segoe UI", Arial, sans-serif; background: #f1f7fc; color: #102659; margin: 0; padding: 28px 18px; }
                .khung { max-width: 1040px; margin: 0 auto; }
                .dau { display: flex; justify-content: space-between; align-items: center; gap: 16px; flex-wrap: wrap; margin-bottom: 18px; padding-bottom: 14px; border-bottom: 2px solid #fd6e88; }
                .dau h1 { margin: 0; font-size: 24px; }
                .chu-mo { color: #596b85; font-size: 13px; }
                .luoi-the { display: grid; grid-template-columns: repeat(auto-fit, minmax(210px, 1fr)); gap: 14px; margin: 16px 0; }
                .the-thong-ke, .the { background: #fff; border: 1px solid #dce7f2; border-radius: 14px; padding: 16px 18px; }
                .the-thong-ke span { display: block; font-size: 12px; color: #596b85; }
                .the-thong-ke strong { font-size: 24px; color: #102659; }
                table { width: 100%; border-collapse: collapse; font-size: 14px; }
                th, td { text-align: left; padding: 10px 12px; border-bottom: 1px solid #e7eff7; }
                th { background: #dbf2fc; color: #102659; font-weight: 700; }
                .nut { background: #102659; color: #fff; border: 0; border-radius: 9px; padding: 10px 16px; font-weight: 700; cursor: pointer; }
                @media print { .khong-in { display: none; } body { background: #fff; padding: 0; } }
              </style>
            </head>
            <body>
              <div class="khung">
                <div class="dau">
                  <div>
                    <h1>DGVeRe · Kết xuất trình duyệt bằng XSLT</h1>
                    <p class="chu-mo">Tệp XML: {{cauHinh.TenTepXml}} | Stylesheet: {{cauHinh.TenTepXslt}}</p>
                  </div>
                  <button class="nut khong-in" onclick="window.print()">In / Lưu PDF</button>
                </div>
                {{ketQuaHtml}}
              </div>
            </body>
            </html>
            """;
        return Content(trangHtml, "text/html; charset=utf-8");
    }

    [HttpGet]
    public IActionResult KiemTraXsd(string schema = "QuyTacGiaVe", bool mauLoi = false)
    {
        var danhSachSchema = dongBoXml.LayDanhSachSchema().ToList();
        var chuanSchema = danhSachSchema.FirstOrDefault(s =>
            string.Equals(s, schema, StringComparison.OrdinalIgnoreCase)) ?? "QuyTacGiaVe";
        var noiDung = dongBoXml.TaoMauXmlTheoSchema(chuanSchema, mauLoi);
        var duongDanXsd = dongBoXml.LayDuongDanSchema(chuanSchema);

        return View(new KiemTraXsdViewModel
        {
            SchemaDangChon = chuanSchema,
            NoiDungXml = noiDung,
            CacSchema = danhSachSchema,
            KetQua = KiemTraXml.KiemTraChiTiet(noiDung, duongDanXsd, $"{chuanSchema} (mẫu)", $"{chuanSchema}.xsd"),
            SucKhoeHeThong = dongBoXml.KiemTraSucKhoeTatCaXml()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult KiemTraXsd(string schema, string noiDungXml)
    {
        var danhSachSchema = dongBoXml.LayDanhSachSchema().ToList();
        var chuanSchema = danhSachSchema.FirstOrDefault(s =>
            string.Equals(s, schema, StringComparison.OrdinalIgnoreCase)) ?? "QuyTacGiaVe";
        var duongDanXsd = dongBoXml.LayDuongDanSchema(chuanSchema);

        return View(new KiemTraXsdViewModel
        {
            SchemaDangChon = chuanSchema,
            NoiDungXml = noiDungXml ?? "",
            CacSchema = danhSachSchema,
            KetQua = KiemTraXml.KiemTraChiTiet(noiDungXml ?? "", duongDanXsd, "Tài liệu nhập", $"{chuanSchema}.xsd"),
            SucKhoeHeThong = dongBoXml.KiemTraSucKhoeTatCaXml()
        });
    }

    [HttpGet]
    public IActionResult DichVuRss() => View();

    private string ChuanHoaTenBang(string? bang)
    {
        var danhMuc = dongBoXml.LayDanhMucBang();
        return danhMuc.FirstOrDefault(b => string.Equals(b.TenBang, bang, StringComparison.OrdinalIgnoreCase))?.TenBang
            ?? "NhaXe";
    }
}
