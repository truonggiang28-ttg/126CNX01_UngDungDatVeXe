using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using DGVeRe.Models;
using DGVeRe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DGVeRe.Controllers.KhachHang;

public sealed class KhachHangController : Controller
{
    private const string KhoaPhien = "DGVeRe.DatVeDangTienHanh";
    private readonly KhoDuLieuSql khoDuLieu;
    private readonly GiaVeXml giaVeXml;
    private readonly GoiYGheXml goiYGheXml;
    private readonly GiaoDienXml giaoDienXml;
    private readonly TinhThanhXml tinhThanhXml;

    public KhachHangController(KhoDuLieuSql khoDuLieu, GiaVeXml giaVeXml,
        GoiYGheXml goiYGheXml, GiaoDienXml giaoDienXml, TinhThanhXml tinhThanhXml)
    {
        this.khoDuLieu = khoDuLieu;
        this.giaVeXml = giaVeXml;
        this.goiYGheXml = goiYGheXml;
        this.giaoDienXml = giaoDienXml;
        this.tinhThanhXml = tinhThanhXml;
    }

    private int MaNguoiDangNhap() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private PhienDatVe? LayPhien()
    {
        var noiDung = HttpContext.Session.GetString(KhoaPhien);
        return string.IsNullOrEmpty(noiDung) ? null : JsonSerializer.Deserialize<PhienDatVe>(noiDung);
    }
    private void LuuPhien(PhienDatVe phien) =>
        HttpContext.Session.SetString(KhoaPhien, JsonSerializer.Serialize(phien));
    private ChuyenXe? LayChuyenConBan(int maChuyen)
    {
        var chuyen = khoDuLieu.LayChuyen(maChuyen);
        return chuyen is not null && chuyen.GioKhoiHanh > DateTime.Now && chuyen.TrangThai == "MoBan"
            ? chuyen : null;
    }
    private ChuyenXe GanGia(ChuyenXe chuyen)
    {
        chuyen.GiaHienThi = giaVeXml.TinhGia(chuyen, DateTime.Now);
        return chuyen;
    }
    private bool KiemTraGheConTrong(PhienDatVe phien, ChuyenXe chuyen)
    {
        if (phien.CacGhe.Count is < 1 or > 8 ||
            phien.CacGhe.Distinct(StringComparer.OrdinalIgnoreCase).Count() != phien.CacGhe.Count)
            return false;
        var ghe = goiYGheXml.LaySoDoVaGoiY(chuyen.SoGhe, khoDuLieu.LayGheDaDat(chuyen.MaChuyen), "");
        return phien.CacGhe.All(ma => ghe.Any(g =>
            string.Equals(g.MaGhe, ma, StringComparison.OrdinalIgnoreCase) && !g.DaDat));
    }
    private bool KiemTraDiem(PhienDatVe phien)
    {
        var don = khoDuLieu.LayTramChoChuyen(phien.MaChuyen, true)
            .FirstOrDefault(t => t.MaTram == phien.MaTramDon);
        return don is not null && khoDuLieu.LayTramChoChuyen(phien.MaChuyen, false)
            .Any(t => t.MaTram == phien.MaTramTra &&
                      t.PhutSauXuatBen > don.PhutSauXuatBen);
    }

    public IActionResult TrangChu()
    {
        ViewBag.TinhThanh = tinhThanhXml.LayDanhSachTinh();
        return View(khoDuLieu.TimChuyen(null, null, null).Take(8).Select(GanGia).ToList());
    }

    [HttpGet]
    public IActionResult TimChuyenXe(string? diemDi, string? diemDen, DateTime? ngayDi)
    {
        ViewBag.TinhThanh = tinhThanhXml.LayDanhSachTinh();
        if ((!string.IsNullOrWhiteSpace(diemDi) && !tinhThanhXml.LaTinhHopLe(diemDi)) ||
            (!string.IsNullOrWhiteSpace(diemDen) && !tinhThanhXml.LaTinhHopLe(diemDen)))
            return BadRequest("Điểm đi và điểm đến phải được chọn từ danh sách tỉnh/thành.");
        if (!string.IsNullOrWhiteSpace(diemDi) &&
            string.Equals(diemDi, diemDen, StringComparison.OrdinalIgnoreCase))
            return BadRequest("Điểm đi và điểm đến phải khác nhau.");
        return View(new TimChuyenXeViewModel
        {
            DiemDi = diemDi, DiemDen = diemDen, NgayDi = ngayDi,
            DanhSachChuyen = khoDuLieu.TimChuyen(diemDi, diemDen, ngayDi).Select(GanGia).ToList()
        });
    }

    [HttpGet]
    public IActionResult ChonGhe(int id, string soThich = "")
    {
        var chuyen = LayChuyenConBan(id);
        if (chuyen is null) return NotFound("Chuyến không tồn tại hoặc đã ngừng bán.");
        var phien = LayPhien();
        var danhSach = goiYGheXml.LaySoDoVaGoiY(chuyen.SoGhe, khoDuLieu.LayGheDaDat(id), soThich);
        var daChon = phien?.MaChuyen == id ? phien.CacGhe : new List<string>();
        return View(new ChonGheViewModel
        {
            ChuyenXe = GanGia(chuyen), SoThich = soThich,
            DanhSachGhe = danhSach,
            GheDaChon = daChon.Where(ma => danhSach.Any(g => g.MaGhe == ma && !g.DaDat)).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ChonNhieuGhe(int maChuyen, List<string> maGhe)
    {
        var chuyen = LayChuyenConBan(maChuyen);
        if (chuyen is null) return NotFound();
        var phien = new PhienDatVe { MaChuyen = maChuyen,
            CacGhe = (maGhe ?? new List<string>()).Select(g => g.Trim()).ToList() };
        if (!KiemTraGheConTrong(phien, chuyen))
        {
            TempData["ThongBao"] = "Chọn 1–8 ghế còn trống. Một số ghế có thể vừa được đặt.";
            return RedirectToAction(nameof(ChonGhe), new { id = maChuyen });
        }
        var cu = LayPhien();
        if (cu?.MaChuyen == maChuyen)
        {
            phien.MaTramDon = cu.MaTramDon;
            phien.MaTramTra = cu.MaTramTra;
            phien.GhiChuDon = cu.GhiChuDon;
            phien.HoTen = cu.HoTen;
            phien.SoDienThoai = cu.SoDienThoai;
        }
        LuuPhien(phien);
        return RedirectToAction(nameof(XacNhanDiemDon));
    }

    [HttpGet]
    public IActionResult XacNhanDiemDon()
    {
        var phien = LayPhien();
        if (phien is null) return RedirectToAction(nameof(TimChuyenXe));
        var chuyen = LayChuyenConBan(phien.MaChuyen);
        if (chuyen is null) return RedirectToAction(nameof(TimChuyenXe));
        return View(new XacNhanDiemDonViewModel
        {
            ChuyenXe = GanGia(chuyen), CacGhe = phien.CacGhe,
            MaTramDon = phien.MaTramDon, GhiChuDon = phien.GhiChuDon,
            DanhSachTram = khoDuLieu.LayTramChoChuyen(chuyen.MaChuyen, true),
            TongTien = chuyen.GiaHienThi * phien.CacGhe.Count
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuDiemDon(int maTramDon, string? ghiChuDon)
    {
        var phien = LayPhien();
        if (phien is null) return RedirectToAction(nameof(TimChuyenXe));
        if (!khoDuLieu.LayTramChoChuyen(phien.MaChuyen, true).Any(t => t.MaTram == maTramDon))
            return BadRequest("Điểm đón chưa được nhà xe cho phép.");
        phien.MaTramDon = maTramDon;
        phien.GhiChuDon = (ghiChuDon ?? "").Trim();
        if (phien.GhiChuDon.Length > 300) return BadRequest("Ghi chú quá dài.");
        LuuPhien(phien);
        return RedirectToAction(nameof(XacNhanDiemTra));
    }

    [HttpGet]
    public IActionResult XacNhanDiemTra()
    {
        var phien = LayPhien();
        if (phien is null) return RedirectToAction(nameof(TimChuyenXe));
        var chuyen = LayChuyenConBan(phien.MaChuyen);
        if (chuyen is null) return RedirectToAction(nameof(TimChuyenXe));
        var tramDon = khoDuLieu.LayTramChoChuyen(phien.MaChuyen, true)
            .FirstOrDefault(t => t.MaTram == phien.MaTramDon);
        if (tramDon is null) return RedirectToAction(nameof(XacNhanDiemDon));
        return View(new XacNhanDiemTraViewModel
        {
            ChuyenXe = GanGia(chuyen), CacGhe = phien.CacGhe,
            MaTramDon = phien.MaTramDon, TenTramDon = tramDon.TenTram,
            MaTramTra = phien.MaTramTra,
            DanhSachTram = khoDuLieu.LayTramChoChuyen(phien.MaChuyen, false)
                .Where(t => t.PhutSauXuatBen > tramDon.PhutSauXuatBen).ToList(),
            TongTien = chuyen.GiaHienThi * phien.CacGhe.Count
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuDiemTra(int maTramTra)
    {
        var phien = LayPhien();
        if (phien is null) return RedirectToAction(nameof(TimChuyenXe));
        var don = khoDuLieu.LayTramChoChuyen(phien.MaChuyen, true)
            .FirstOrDefault(t => t.MaTram == phien.MaTramDon);
        if (don is null) return RedirectToAction(nameof(XacNhanDiemDon));
        if (!khoDuLieu.LayTramChoChuyen(phien.MaChuyen, false)
            .Any(t => t.MaTram == maTramTra && t.PhutSauXuatBen > don.PhutSauXuatBen))
            return BadRequest("Điểm trả không hợp lệ hoặc nằm trước điểm đón.");
        phien.MaTramTra = maTramTra;
        LuuPhien(phien);
        return RedirectToAction(nameof(ThongTinHanhKhach));
    }

    [HttpGet]
    public IActionResult ThongTinHanhKhach()
    {
        var phien = LayPhien();
        if (phien is null) return RedirectToAction(nameof(TimChuyenXe));
        if (!KiemTraDiem(phien)) return RedirectToAction(nameof(XacNhanDiemDon));
        var chuyen = LayChuyenConBan(phien.MaChuyen);
        if (chuyen is null) return RedirectToAction(nameof(TimChuyenXe));
        return View(new ThongTinHanhKhachViewModel
        {
            ChuyenXe = GanGia(chuyen), CacGhe = phien.CacGhe,
            HoTen = phien.HoTen, SoDienThoai = phien.SoDienThoai,
            TongTien = chuyen.GiaHienThi * phien.CacGhe.Count
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuThongTin(string hoTen, string soDienThoai)
    {
        var phien = LayPhien();
        if (phien is null) return RedirectToAction(nameof(TimChuyenXe));
        if (string.IsNullOrWhiteSpace(hoTen) || hoTen.Length > 120 ||
            !Regex.IsMatch(soDienThoai ?? "", @"^0\d{9}$"))
        {
            TempData["ThongBao"] = "Vui lòng nhập họ tên và số điện thoại hợp lệ (10 số).";
            return RedirectToAction(nameof(ThongTinHanhKhach));
        }
        phien.HoTen = hoTen.Trim();
        phien.SoDienThoai = soDienThoai ?? "";
        LuuPhien(phien);
        return RedirectToAction(nameof(ThanhToan));
    }

    [Authorize, HttpGet]
    public IActionResult ThanhToan()
    {
        var phien = LayPhien();
        if (phien is null) return RedirectToAction(nameof(TimChuyenXe));
        var chuyen = LayChuyenConBan(phien.MaChuyen);
        if (chuyen is null) return RedirectToAction(nameof(TimChuyenXe));
        if (!KiemTraDiem(phien)) return RedirectToAction(nameof(XacNhanDiemDon));
        if (string.IsNullOrWhiteSpace(phien.HoTen) ||
            !Regex.IsMatch(phien.SoDienThoai, @"^0\d{9}$"))
            return RedirectToAction(nameof(ThongTinHanhKhach));
        if (!KiemTraGheConTrong(phien, chuyen))
        {
            TempData["ThongBao"] = "Ghế đã thay đổi trong khi bạn chọn điểm đón/trả. Hãy chọn lại.";
            return RedirectToAction(nameof(ChonGhe), new { id = phien.MaChuyen });
        }
        var don = khoDuLieu.LayTramChoChuyen(phien.MaChuyen, true)
            .First(t => t.MaTram == phien.MaTramDon);
        var tra = khoDuLieu.LayTramChoChuyen(phien.MaChuyen, false)
            .First(t => t.MaTram == phien.MaTramTra);
        return View(new ThanhToanViewModel
        {
            ChuyenXe = GanGia(chuyen), CacGhe = phien.CacGhe,
            HoTen = phien.HoTen, SoDienThoai = phien.SoDienThoai,
            TramDon = don, TramTra = tra, GhiChuDon = phien.GhiChuDon,
            GiaMotGhe = chuyen.GiaHienThi
        });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult DatVe(string hinhThucThanhToan)
    {
        var phien = LayPhien();
        if (phien is null) return RedirectToAction(nameof(TimChuyenXe));
        var chuyen = LayChuyenConBan(phien.MaChuyen);
        if (chuyen is null) return RedirectToAction(nameof(TimChuyenXe));
        if (!KiemTraDiem(phien) || string.IsNullOrWhiteSpace(phien.HoTen) ||
            !Regex.IsMatch(phien.SoDienThoai, @"^0\d{9}$"))
            return RedirectToAction(nameof(XacNhanDiemDon));
        if (hinhThucThanhToan is not ("TaiQuay" or "MoPhong")) return BadRequest();
        if (!KiemTraGheConTrong(phien, chuyen))
        {
            TempData["ThongBao"] = "Ghế vừa được đặt. Vui lòng chọn lại.";
            return RedirectToAction(nameof(ChonGhe), new { id = phien.MaChuyen });
        }
        try
        {
            var maNhom = "DGV-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
            khoDuLieu.TaoNhieuVe(phien, MaNguoiDangNhap(), giaVeXml.TinhGia(chuyen, DateTime.Now), maNhom);
            if (hinhThucThanhToan == "MoPhong")
                khoDuLieu.CapNhatThanhToanNhieu(maNhom, MaNguoiDangNhap(), "DaThanhToan");
            HttpContext.Session.Remove(KhoaPhien);
            return RedirectToAction(nameof(KetQuaDatVe), new { maNhom });
        }
        catch (InvalidOperationException loi)
        {
            TempData["ThongBao"] = loi.Message;
            return RedirectToAction(nameof(ChonGhe), new { id = phien.MaChuyen });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult HuyDatVe()
    {
        HttpContext.Session.Remove(KhoaPhien);
        TempData["ThongBao"] = "Đã hủy quy trình chọn ghế. Không có vé nào được tạo.";
        return RedirectToAction(nameof(TimChuyenXe));
    }

    [Authorize, HttpGet]
    public IActionResult KetQuaDatVe(string maNhom)
    {
        if (string.IsNullOrWhiteSpace(maNhom) || maNhom.Length > 40) return BadRequest();
        var danhSach = khoDuLieu.LayVeTheoNhom(maNhom, MaNguoiDangNhap());
        if (danhSach.Count == 0) return NotFound();
        return View(new KetQuaDatVeViewModel { DanhSachVe = danhSach });
    }

    [Authorize]
    public IActionResult VeCuaToi() => View(khoDuLieu.LayVeCuaKhach(MaNguoiDangNhap()));

    [Authorize]
    public IActionResult XemVe(int id)
    {
        var ve = khoDuLieu.LayVe(id);
        if (ve is null) return NotFound();
        if (ve.MaTaiKhoan != MaNguoiDangNhap() && !User.IsInRole("QuanTri")) return Forbid();
        ViewBag.MaVe = ve.MaVe;
        return View(model: giaoDienXml.TaoVeHtml(ve, false));
    }

    [Authorize]
    public IActionResult InVe(int id)
    {
        var ve = khoDuLieu.LayVe(id);
        if (ve is null) return NotFound();
        if (ve.MaTaiKhoan != MaNguoiDangNhap() && !User.IsInRole("QuanTri")) return Forbid();
        var noiDung = giaoDienXml.TaoVeHtml(ve, true);
        return Content("<!doctype html><html lang='vi'><meta charset='utf-8'><title>In vé DGVeRe</title>" +
            "<body>" + noiDung + "<p style='text-align:center'><button onclick='window.print()'>In / Lưu PDF</button></p></body></html>",
            "text/html; charset=utf-8");
    }

    [Authorize, HttpGet]
    public IActionResult BaoCaoLechTuyen(int maVe)
    {
        var ve = khoDuLieu.LayVe(maVe);
        if (ve is null || ve.MaTaiKhoan != MaNguoiDangNhap()) return NotFound();
        return View(new BaoCaoKhanViewModel
        {
            VeXe = ve, LoTrinhCongBo = khoDuLieu.LayLoTrinhChuyen(ve.MaChuyen)
        });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult GuiBaoCaoLechTuyen(int maVe, string moTa, string? viTriThongBao)
    {
        var ve = khoDuLieu.LayVe(maVe);
        if (ve is null || ve.MaTaiKhoan != MaNguoiDangNhap()) return NotFound();
        if (string.IsNullOrWhiteSpace(moTa) || moTa.Trim().Length < 12 || moTa.Length > 800 ||
            (viTriThongBao?.Length ?? 0) > 240)
        {
            TempData["ThongBao"] = "Mô tả tình huống từ 12 đến 800 ký tự; vị trí tối đa 240 ký tự.";
            return RedirectToAction(nameof(BaoCaoLechTuyen), new { maVe });
        }
        try
        {
            khoDuLieu.GuiBaoCaoKhan(maVe, MaNguoiDangNhap(), moTa.Trim(), viTriThongBao?.Trim() ?? "");
            TempData["ThongBao"] = "Báo cáo đã chuyển đến trung tâm điều hành. Nếu có nguy hiểm tức thời, hãy liên hệ nhân viên xe hoặc cơ quan hỗ trợ khẩn cấp phù hợp.";
            return RedirectToAction(nameof(XemVe), new { id = maVe });
        }
        catch (InvalidOperationException loi)
        {
            TempData["ThongBao"] = loi.Message;
            return RedirectToAction(nameof(BaoCaoLechTuyen), new { maVe });
        }
    }

    public IActionResult TrangLoi() => View();
}
