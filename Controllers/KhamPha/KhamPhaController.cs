using DGVeRe.Services;
using Microsoft.AspNetCore.Mvc;

namespace DGVeRe.Controllers.KhamPha;

public sealed class KhamPhaController : Controller
{
    private readonly TimKiemBenNgoai timKiem;
    public KhamPhaController(TimKiemBenNgoai timKiem) => this.timKiem=timKiem;

    [HttpGet] public IActionResult TrangChu() => View();
    [HttpGet]
    public async Task<IActionResult> TimKiem(string? tuKhoa,CancellationToken huy)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa) || tuKhoa.Trim().Length<2) return Json(Array.Empty<object>());
        if (tuKhoa.Length>100) return BadRequest("Từ khóa tối đa 100 ký tự.");
        return Json(await timKiem.TimKiem(tuKhoa,huy));
    }
}
