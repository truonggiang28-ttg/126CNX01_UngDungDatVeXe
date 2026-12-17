using System.Security.Claims;
using DGVeRe.Models;
using DGVeRe.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DGVeRe.Controllers.TaiKhoan;

public sealed class TaiKhoanController : Controller
{
    private readonly KhoDuLieuSql khoDuLieu;
    public TaiKhoanController(KhoDuLieuSql khoDuLieu) => this.khoDuLieu = khoDuLieu;

    [HttpGet]
    public IActionResult DangNhap(string? returnUrl = null)
    {
        ViewBag.DuongDanTroLai = returnUrl;
        return View(new DangNhapViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(DangNhapViewModel duLieu, string? returnUrl = null)
    {
        ViewBag.DuongDanTroLai = returnUrl;
        if (!ModelState.IsValid) return View(duLieu);
        var taiKhoan = khoDuLieu.LayTaiKhoan(duLieu.Email.Trim());
        if (taiKhoan is null || !MaHoaMatKhau.KiemTra(duLieu.MatKhau,taiKhoan.MatKhauMaHoa))
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không chính xác.");
            return View(duLieu);
        }
        var danhTinh = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier,taiKhoan.MaTaiKhoan.ToString()),
            new Claim(ClaimTypes.Name,taiKhoan.HoTen),
            new Claim(ClaimTypes.Email,taiKhoan.Email),
            new Claim(ClaimTypes.Role,taiKhoan.VaiTro)
        },CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(danhTinh));
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return taiKhoan.VaiTro == "QuanTri" ? RedirectToAction("TongQuan","QuanTri") : RedirectToAction("TrangChu","KhachHang");
    }

    [HttpGet] public IActionResult DangKy() => View(new DangKyViewModel());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DangKy(DangKyViewModel duLieu)
    {
        if (!ModelState.IsValid) return View(duLieu);
        if (khoDuLieu.LayTaiKhoan(duLieu.Email.Trim()) is not null)
        {
            ModelState.AddModelError("Email","Email đã được đăng ký.");
            return View(duLieu);
        }
        try
        {
            khoDuLieu.TaoTaiKhoan(new DGVeRe.Models.TaiKhoan {
                HoTen=duLieu.HoTen.Trim(),Email=duLieu.Email.Trim(),
                MatKhauMaHoa=MaHoaMatKhau.TaoMa(duLieu.MatKhau),VaiTro="KhachHang" });
        }
        catch (SqlException loi) when (loi.Number is 2601 or 2627)
        {
            ModelState.AddModelError("Email","Email đã được đăng ký.");
            return View(duLieu);
        }
        TempData["ThongBao"] = "Đăng ký thành công. Vui lòng đăng nhập.";
        return RedirectToAction(nameof(DangNhap));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("TrangChu","KhachHang");
    }

    public IActionResult TuChoi() => View();
}
