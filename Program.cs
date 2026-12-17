using DGVeRe.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var boTaoUngDung = WebApplication.CreateBuilder(args);
boTaoUngDung.Services.AddControllersWithViews();
boTaoUngDung.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(tuyChon =>
    {
        tuyChon.LoginPath = "/TaiKhoan/DangNhap";
        tuyChon.AccessDeniedPath = "/TaiKhoan/TuChoi";
        tuyChon.Cookie.Name = "DGVeRe.XacThuc";
        tuyChon.Cookie.HttpOnly = true;
        tuyChon.ExpireTimeSpan = TimeSpan.FromHours(6);
    });
boTaoUngDung.Services.AddAuthorization();
boTaoUngDung.Services.AddSingleton<KhoDuLieuSql>();
boTaoUngDung.Services.AddSingleton<GiaoDienXml>();
boTaoUngDung.Services.AddSingleton<GiaVeXml>();
boTaoUngDung.Services.AddSingleton<GoiYGheXml>();
boTaoUngDung.Services.AddSingleton<TinhThanhXml>();
boTaoUngDung.Services.AddSingleton<DongBoXmlSql>();
boTaoUngDung.Services.AddDistributedMemoryCache();
boTaoUngDung.Services.AddSession(tuyChon =>
{
    tuyChon.Cookie.Name = "DGVeRe.PhienDatVe";
    tuyChon.Cookie.HttpOnly = true;
    tuyChon.IdleTimeout = TimeSpan.FromMinutes(25);
    tuyChon.Cookie.IsEssential = true;
});
boTaoUngDung.Services.AddHttpClient<TimKiemBenNgoai>(http =>
{
    http.Timeout = TimeSpan.FromSeconds(9);
    http.DefaultRequestHeaders.UserAgent.ParseAdd("DGVeRe/1.0 (+https://localhost)");
});

var ungDung = boTaoUngDung.Build();

// Kiem tra ngay khi khoi dong: khong co du lieu gia, khong co che do du phong.
using (var phamVi = ungDung.Services.CreateScope())
    phamVi.ServiceProvider.GetRequiredService<KhoDuLieuSql>().KiemTraCoSoDuLieu();

if (!ungDung.Environment.IsDevelopment())
{
    ungDung.UseExceptionHandler("/KhachHang/TrangLoi");
    ungDung.UseHsts();
}
ungDung.UseHttpsRedirection();
ungDung.UseStaticFiles();
ungDung.UseRouting();
ungDung.UseSession();
ungDung.UseAuthentication();
ungDung.UseAuthorization();
ungDung.MapControllerRoute("macDinh", "{controller=KhachHang}/{action=TrangChu}/{id?}");
ungDung.Run();
