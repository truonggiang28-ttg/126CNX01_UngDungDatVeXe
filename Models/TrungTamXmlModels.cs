namespace DGVeRe.Models;

public sealed class QuyTacGiaVeModel
{
    public string Ma { get; set; } = "";
    public string Loai { get; set; } = "NgayLe";
    public string? Ngay { get; set; }
    public int? SoNgayToiThieu { get; set; }
    public int? SoGioToiDa { get; set; }
    public decimal PhanTram { get; set; }
}

public sealed class ChiTietApDungGia
{
    public string MaQuyTac { get; set; } = "";
    public string Loai { get; set; } = "";
    public decimal PhanTram { get; set; }
    public decimal GiaSauKhiApDung { get; set; }
}

public sealed class LoiKiemTraXml
{
    public int Dong { get; set; }
    public int Cot { get; set; }
    public string MucDo { get; set; } = "Error";
    public string NoiDung { get; set; } = "";
}

public sealed class KetQuaKiemTraXml
{
    public bool HopLe { get; set; }
    public string TenTaiLieu { get; set; } = "";
    public string TenSchema { get; set; } = "";
    public List<LoiKiemTraXml> DanhSachLoi { get; set; } = new();
}

public sealed class ThongTinTepXml
{
    public string TenBang { get; set; } = "";
    public string TieuDe { get; set; } = "";
    public string TenTep { get; set; } = "";
    public string TenSchema { get; set; } = "";
    public bool DaTonTai { get; set; }
    public bool HoTroSuaDom { get; set; }
    public bool HoTroDongBoSql { get; set; }
    public int SoBanGhi { get; set; }
    public long KichThuocBytes { get; set; }
    public DateTime? CapNhatLuc { get; set; }
    public bool HopLeXsd { get; set; }
    public string ThongBaoLoi { get; set; } = "";
}

public sealed class DuLieuXmlViewModel
{
    public string BangDangChon { get; set; } = "NhaXe";
    public List<ThongTinTepXml> CacTep { get; set; } = new();
    public List<NhaXe> DanhSachNhaXeXml { get; set; } = new();
    public List<TuyenDuong> DanhSachTuyenXml { get; set; } = new();
    public List<string> DanhSachTinh { get; set; } = new();
    public NhaXe? NhaXeDangSua { get; set; }
    public TuyenDuong? TuyenDangSua { get; set; }
    public string NoiDungXmlTho { get; set; } = "";
}

public sealed class TimKiemXsltViewModel
{
    public string BangDangChon { get; set; } = "NhaXe";
    public string TuKhoa { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public string KetQuaHtml { get; set; } = "";
    public string TenTepXml { get; set; } = "";
    public string TenTepXslt { get; set; } = "";
}

public sealed class KiemTraXsdViewModel
{
    public string SchemaDangChon { get; set; } = "QuyTacGiaVe";
    public string NoiDungXml { get; set; } = "";
    public List<string> CacSchema { get; set; } = new();
    public KetQuaKiemTraXml? KetQua { get; set; }
    public List<KetQuaKiemTraXml> SucKhoeHeThong { get; set; } = new();
}
