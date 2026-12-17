using DGVeRe.Models;
using DGVeRe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DGVeRe.Controllers.QuanTri;

[Authorize(Roles="QuanTri")]
public sealed class QuanTriController : Controller
{
    private readonly KhoDuLieuSql khoDuLieu;
    private readonly GiaoDienXml giaoDienXml;
    private readonly TinhThanhXml tinhThanhXml;
    public QuanTriController(KhoDuLieuSql khoDuLieu,GiaoDienXml giaoDienXml,TinhThanhXml tinhThanhXml)
    {
        this.khoDuLieu=khoDuLieu;
        this.giaoDienXml=giaoDienXml;
        this.tinhThanhXml=tinhThanhXml;
    }

    public IActionResult TongQuan()
    {
        ViewBag.SoNhaXe=khoDuLieu.LayDanhSachNhaXe().Count;
        ViewBag.SoChuyen=khoDuLieu.LayDanhSachChuyen().Count;
        ViewBag.SoVe=khoDuLieu.LayTatCaVe().Count;
        ViewBag.SoCanhBao=khoDuLieu.DemBaoCaoKhanChuaXuLy();
        return View();
    }

    public IActionResult NhaXe() => View(khoDuLieu.LayDanhSachNhaXe());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuNhaXe(NhaXe nhaXe)
    {
        if (string.IsNullOrWhiteSpace(nhaXe.TenNhaXe)) return BadRequest("Tên nhà xe không được trống.");
        khoDuLieu.LuuNhaXe(nhaXe);return RedirectToAction(nameof(NhaXe));
    }

    public IActionResult TuyenDuong()
    {
        ViewBag.TinhThanh=tinhThanhXml.LayDanhSachTinh();
        return View(khoDuLieu.LayDanhSachTuyen());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuTuyen(TuyenDuong tuyen)
    {
        if (!tinhThanhXml.LaTinhHopLe(tuyen.DiemDi) ||
            !tinhThanhXml.LaTinhHopLe(tuyen.DiemDen) ||
            string.Equals(tuyen.DiemDi,tuyen.DiemDen,StringComparison.OrdinalIgnoreCase) ||
            tuyen.QuangDuongKm <= 0)
            return BadRequest("Dữ liệu tuyến đường chưa hợp lệ.");
        khoDuLieu.LuuTuyen(tuyen);return RedirectToAction(nameof(TuyenDuong));
    }

    public IActionResult TramDung()
    {
        ViewBag.CacTuyen=khoDuLieu.LayDanhSachTuyen();
        ViewBag.CacNhaXe=khoDuLieu.LayDanhSachNhaXe();
        return View(khoDuLieu.LayDanhSachTram());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuTram(TramDung tram)
    {
        if (string.IsNullOrWhiteSpace(tram.TenTram) || tram.MaTuyen<=0 ||
            (!tram.LaDiemDon && !tram.LaDiemTra) || tram.PhutSauXuatBen<0)
            return BadRequest("Trạm dừng phải có tên, tuyến, thời gian và loại điểm đón/trả hợp lệ.");
        khoDuLieu.LuuTram(tram);return RedirectToAction(nameof(TramDung));
    }

    public IActionResult XeKhach()
    {
        ViewBag.CacNhaXe=khoDuLieu.LayDanhSachNhaXe();
        return View(khoDuLieu.LayDanhSachXe());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuXe(XeKhach xe)
    {
        if (string.IsNullOrWhiteSpace(xe.BienSo) || xe.MaNhaXe<=0 || !(new[]{8,12,16}).Contains(xe.SoGhe))
            return BadRequest("Xe phải có biển số, nhà xe và sơ đồ ghế hỗ trợ (8, 12, 16).");
        khoDuLieu.LuuXe(xe);return RedirectToAction(nameof(XeKhach));
    }

    public IActionResult ChuyenXe()
    {
        ViewBag.CacTuyen=khoDuLieu.LayDanhSachTuyen();
        ViewBag.CacXe=khoDuLieu.LayDanhSachXe();
        return View(khoDuLieu.LayDanhSachChuyen());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult LuuChuyen(ChuyenXe chuyen)
    {
        if (chuyen.MaTuyen<=0 || chuyen.MaXe<=0 || chuyen.GiaCoBan<=0 || chuyen.GioKhoiHanh==default
            || chuyen.GioDenDuKien is null || chuyen.GioDenDuKien <= chuyen.GioKhoiHanh)
            return BadRequest("Thông tin chuyến xe chưa hợp lệ.");
        if (chuyen.TrangThai is not ("MoBan" or "TamDung")) return BadRequest("Trạng thái không hợp lệ.");
        khoDuLieu.LuuChuyen(chuyen);return RedirectToAction(nameof(ChuyenXe));
    }

    public IActionResult VeXe() => View(khoDuLieu.LayTatCaVe());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CapNhatVe(int maVe,string trangThai)
    {
        if (trangThai is not ("ChoThanhToan" or "DaThanhToan" or "DaHuy")) return BadRequest();
        khoDuLieu.CapNhatThanhToan(maVe,trangThai);
        return RedirectToAction(nameof(VeXe));
    }

    [HttpGet]
    public IActionResult BaoCaoKhan() => View(khoDuLieu.LayBaoCaoKhan());

    [HttpGet]
    public IActionResult DemCanhBao() => Json(new { soLuong=khoDuLieu.DemBaoCaoKhanChuaXuLy() });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult XuLyBaoCaoKhan(int maBaoCao,string trangThai,string? ghiChuXuLy)
    {
        if (trangThai is not ("DangXuLy" or "DaXuLy") || (ghiChuXuLy?.Length ?? 0)>600)
            return BadRequest("Dữ liệu xử lý không hợp lệ.");
        khoDuLieu.XuLyBaoCaoKhan(maBaoCao,trangThai,ghiChuXuLy?.Trim()??"");
        TempData["ThongBao"]="Đã cập nhật trạng thái cảnh báo.";
        return RedirectToAction(nameof(BaoCaoKhan));
    }

    public IActionResult BaoCao(string loai="doanhthu", string? thang=null)
    {
        if (loai is not ("doanhthu" or "tuyen")) return BadRequest();
        var thangHienTai=DateTime.Today;
        if (!string.IsNullOrWhiteSpace(thang) &&
            !DateTime.TryParseExact(thang,"yyyy-MM",System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,out thangHienTai))
            return BadRequest("Tháng báo cáo không hợp lệ.");
        ViewBag.Loai=loai;
        ViewBag.Thang=thangHienTai.ToString("yyyy-MM");
        var cacTuyen=khoDuLieu.LayBaoCaoTheoTuyen(thangHienTai);
        return View(model:giaoDienXml.TaoBaoCaoHtml(cacTuyen,loai,thangHienTai));
    }
}
