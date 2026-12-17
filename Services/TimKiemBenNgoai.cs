using System.Text.Json;
using System.Xml.Linq;
using DGVeRe.Models;

namespace DGVeRe.Services;

/// <summary>Tra cuu internet qua hai endpoint cong khai co dinh, khong scrape website bat ky.</summary>
public sealed class TimKiemBenNgoai
{
    private readonly HttpClient http;
    public TimKiemBenNgoai(HttpClient http) => this.http=http;

    public async Task<List<KetQuaKhamPha>> TimKiem(string tuKhoa, CancellationToken huy)
    {
        tuKhoa=tuKhoa.Trim();
        if (tuKhoa.Length<2 || tuKhoa.Length>100) return new();
        var ketQua=new List<KetQuaKhamPha>();
        try
        {
            var duongDan="https://vi.wikipedia.org/w/api.php?action=query&generator=search&gsrsearch="+
                Uri.EscapeDataString(tuKhoa)+"&gsrlimit=5&prop=info&inprop=url&format=json";
            using var taiLieu=JsonDocument.Parse(await http.GetStringAsync(duongDan,huy));
            if (taiLieu.RootElement.TryGetProperty("query",out var truyVan) &&
                truyVan.TryGetProperty("pages",out var danhSach))
            {
                foreach (var trang in danhSach.EnumerateObject())
                {
                    var duLieu=trang.Value;
                    var tieuDe=duLieu.GetProperty("title").GetString() ?? "";
                    var duongDanBai=duLieu.TryGetProperty("fullurl",out var duongDanChuan)
                        ? duongDanChuan.GetString() ?? "" : "";
                    if (Uri.TryCreate(duongDanBai,UriKind.Absolute,out var diaChi) && diaChi.Scheme=="https")
                        ketQua.Add(new KetQuaKhamPha{TieuDe=tieuDe,DuongDan=duongDanBai,Nguon="Wikipedia",MoTa="Bài viết tổng quan"});
                }
            }
        }
        catch (Exception loi) when (loi is HttpRequestException or TaskCanceledException or JsonException) { }
        try
        {
            var duongDan="https://news.google.com/rss/search?q="+Uri.EscapeDataString(tuKhoa)+"&hl=vi&gl=VN&ceid=VN:vi";
            var xml=XDocument.Parse(await http.GetStringAsync(duongDan,huy));
            foreach (var bai in xml.Descendants("item").Take(5))
            {
                var lienKet=(string?)bai.Element("link") ?? "";
                if (Uri.TryCreate(lienKet,UriKind.Absolute,out var diaChi) && diaChi.Scheme=="https")
                    ketQua.Add(new KetQuaKhamPha {
                        TieuDe=(string?)bai.Element("title") ?? "Bài viết",
                        DuongDan=lienKet,Nguon="Google News",MoTa="Tin tức từ nguồn bên ngoài" });
            }
        }
        catch (Exception loi) when (loi is HttpRequestException or TaskCanceledException or System.Xml.XmlException) { }
        return ketQua;
    }
}
