using System.Data;
using Microsoft.Data.SqlClient;
using DGVeRe.Models;

namespace DGVeRe.Services;

/// <summary>Kho du lieu SQL Server duy nhat; khong co che do Demo va khong co fallback.</summary>
public sealed class KhoDuLieuSql
{
    private readonly string chuoiKetNoi;

    public KhoDuLieuSql(IConfiguration cauHinh)
    {
        chuoiKetNoi = cauHinh.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:DefaultConnection.");
        if (string.IsNullOrWhiteSpace(chuoiKetNoi))
            throw new InvalidOperationException("DefaultConnection đang trống.");
    }

    private SqlConnection MoKetNoi()
    {
        var ketNoi = new SqlConnection(chuoiKetNoi);
        ketNoi.Open();
        return ketNoi;
    }

    public void KiemTraCoSoDuLieu()
    {
        using var ketNoi = MoKetNoi();
        using var lenh = new SqlCommand(@"
            IF DB_ID() IS NULL OR OBJECT_ID(N'dbo.ChuyenXe',N'U') IS NULL
                OR OBJECT_ID(N'dbo.TuyenDuong',N'U') IS NULL
                OR OBJECT_ID(N'dbo.NhaXe',N'U') IS NULL
                OR OBJECT_ID(N'dbo.XeKhach',N'U') IS NULL
                OR OBJECT_ID(N'dbo.TramDung',N'U') IS NULL
                OR OBJECT_ID(N'dbo.VeXe',N'U') IS NULL
                OR OBJECT_ID(N'dbo.TaiKhoan',N'U') IS NULL
                OR OBJECT_ID(N'dbo.BaoCaoKhan',N'U') IS NULL
                OR COL_LENGTH('dbo.VeXe','MaNhomDatCho') IS NULL
                OR COL_LENGTH('dbo.VeXe','MaTramTra') IS NULL
                OR COL_LENGTH('dbo.TramDung','LaDiemTra') IS NULL
                OR COL_LENGTH('dbo.ChuyenXe','GioDenDuKien') IS NULL
                THROW 50010, N'Cơ sở dữ liệu DGVeRe chưa có đủ bảng. Hãy chạy Database/TaoCSDL_DGVeRe.sql.', 1;", ketNoi);
        lenh.ExecuteNonQuery();
    }

    private static SqlCommand TaoLenh(SqlConnection ketNoi, string cauSql,
        params (string Ten, object? GiaTri)[] thamSo)
    {
        var lenh = new SqlCommand(cauSql, ketNoi);
        foreach (var (ten, giaTri) in thamSo)
            lenh.Parameters.AddWithValue(ten, giaTri ?? DBNull.Value);
        return lenh;
    }

    private List<T> DocDanhSach<T>(string cauSql, Func<SqlDataReader, T> anhXa,
        params (string Ten, object? GiaTri)[] thamSo)
    {
        using var ketNoi = MoKetNoi();
        using var lenh = TaoLenh(ketNoi, cauSql, thamSo);
        using var boDoc = lenh.ExecuteReader();
        var ketQua = new List<T>();
        while (boDoc.Read()) ketQua.Add(anhXa(boDoc));
        return ketQua;
    }

    private int ThucThi(string cauSql, params (string Ten, object? GiaTri)[] thamSo)
    {
        using var ketNoi = MoKetNoi();
        using var lenh = TaoLenh(ketNoi, cauSql, thamSo);
        return lenh.ExecuteNonQuery();
    }

    private static string Chuoi(SqlDataReader boDoc, string tenCot) =>
        boDoc[tenCot] is DBNull ? "" : Convert.ToString(boDoc[tenCot]) ?? "";
    private static int So(SqlDataReader boDoc, string tenCot) => Convert.ToInt32(boDoc[tenCot]);
    private static decimal Tien(SqlDataReader boDoc, string tenCot) => Convert.ToDecimal(boDoc[tenCot]);
    private static bool Co(SqlDataReader boDoc, string tenCot) => Convert.ToBoolean(boDoc[tenCot]);

    private static NhaXe AnhXaNhaXe(SqlDataReader boDoc) => new()
    {
        MaNhaXe = So(boDoc, "MaNhaXe"), TenNhaXe = Chuoi(boDoc, "TenNhaXe"),
        SoDienThoai = Chuoi(boDoc, "SoDienThoai"), MoTa = Chuoi(boDoc, "MoTa"),
        DangHopTac = Co(boDoc, "DangHopTac")
    };

    private static TuyenDuong AnhXaTuyen(SqlDataReader boDoc) => new()
    {
        MaTuyen = So(boDoc, "MaTuyen"), DiemDi = Chuoi(boDoc, "DiemDi"),
        DiemDen = Chuoi(boDoc, "DiemDen"), QuangDuongKm = So(boDoc, "QuangDuongKm")
    };

    private static TramDung AnhXaTram(SqlDataReader boDoc) => new()
    {
        MaTram = So(boDoc, "MaTram"), MaTuyen = So(boDoc, "MaTuyen"),
        TenTram = Chuoi(boDoc, "TenTram"), DiaChi = Chuoi(boDoc, "DiaChi"),
        ThuTu = So(boDoc, "ThuTu"), LaDiemDon = Co(boDoc, "LaDiemDon"),
        LaDiemTra=Co(boDoc,"LaDiemTra"),
        MaNhaXe=boDoc["MaNhaXe"] is DBNull ? null : So(boDoc,"MaNhaXe"),
        PhutSauXuatBen=So(boDoc,"PhutSauXuatBen")
    };

    private static XeKhach AnhXaXe(SqlDataReader boDoc) => new()
    {
        MaXe = So(boDoc, "MaXe"), MaNhaXe = So(boDoc, "MaNhaXe"),
        TenNhaXe = Chuoi(boDoc, "TenNhaXe"), BienSo = Chuoi(boDoc, "BienSo"),
        LoaiXe = Chuoi(boDoc, "LoaiXe"), SoGhe = So(boDoc, "SoGhe")
    };

    private const string SqlLayChuyen = @"
        SELECT c.MaChuyen,c.MaTuyen,c.MaXe,c.GioKhoiHanh,c.GioDenDuKien,c.GiaCoBan,c.TrangThai,
               t.DiemDi,t.DiemDen,x.BienSo,x.LoaiXe,x.SoGhe,n.TenNhaXe
        FROM dbo.ChuyenXe c
        JOIN dbo.TuyenDuong t ON t.MaTuyen=c.MaTuyen
        JOIN dbo.XeKhach x ON x.MaXe=c.MaXe
        JOIN dbo.NhaXe n ON n.MaNhaXe=x.MaNhaXe";

    private static ChuyenXe AnhXaChuyen(SqlDataReader boDoc) => new()
    {
        MaChuyen = So(boDoc, "MaChuyen"), MaTuyen = So(boDoc, "MaTuyen"),
        MaXe = So(boDoc, "MaXe"), GioKhoiHanh = (DateTime)boDoc["GioKhoiHanh"],
        GioDenDuKien = boDoc["GioDenDuKien"] is DBNull ? null : (DateTime)boDoc["GioDenDuKien"],
        GiaCoBan = Tien(boDoc, "GiaCoBan"), TrangThai = Chuoi(boDoc, "TrangThai"),
        DiemDi = Chuoi(boDoc, "DiemDi"), DiemDen = Chuoi(boDoc, "DiemDen"),
        BienSo = Chuoi(boDoc, "BienSo"), LoaiXe = Chuoi(boDoc, "LoaiXe"),
        SoGhe = So(boDoc, "SoGhe"), TenNhaXe = Chuoi(boDoc, "TenNhaXe")
    };

    private const string SqlLayVe = @"
        SELECT v.*,t.DiemDi,t.DiemDen,c.GioKhoiHanh,c.GioDenDuKien,
               n.TenNhaXe,x.BienSo,s.TenTram AS TenTramDon,s.DiaChi AS DiaChiDon,
               st.TenTram AS TenTramTra,st.DiaChi AS DiaChiTra
        FROM dbo.VeXe v
        JOIN dbo.ChuyenXe c ON c.MaChuyen=v.MaChuyen
        JOIN dbo.TuyenDuong t ON t.MaTuyen=c.MaTuyen
        JOIN dbo.XeKhach x ON x.MaXe=c.MaXe
        JOIN dbo.NhaXe n ON n.MaNhaXe=x.MaNhaXe
        JOIN dbo.TramDung s ON s.MaTram=v.MaTramDon
        LEFT JOIN dbo.TramDung st ON st.MaTram=v.MaTramTra";

    private static VeXe AnhXaVe(SqlDataReader boDoc) => new()
    {
        MaVe = So(boDoc,"MaVe"), MaDatCho = Chuoi(boDoc,"MaDatCho"),
        MaNhomDatCho = Chuoi(boDoc,"MaNhomDatCho"),
        MaChuyen = So(boDoc,"MaChuyen"), MaTaiKhoan = So(boDoc,"MaTaiKhoan"),
        HoTenHanhKhach = Chuoi(boDoc,"HoTenHanhKhach"), SoDienThoai = Chuoi(boDoc,"SoDienThoai"),
        MaGhe = Chuoi(boDoc,"MaGhe"), MaTramDon = So(boDoc,"MaTramDon"),
        MaTramTra = boDoc["MaTramTra"] is DBNull ? null : So(boDoc,"MaTramTra"),
        TenTramTra=Chuoi(boDoc,"TenTramTra"), DiaChiDon=Chuoi(boDoc,"DiaChiDon"),
        DiaChiTra=Chuoi(boDoc,"DiaChiTra"), BienSo=Chuoi(boDoc,"BienSo"),
        GioDenDuKien=boDoc["GioDenDuKien"] is DBNull ? null : (DateTime)boDoc["GioDenDuKien"],
        TenTramDon = Chuoi(boDoc,"TenTramDon"), GhiChuDon = Chuoi(boDoc,"GhiChuDon"),
        SoTien = Tien(boDoc,"SoTien"), TrangThaiThanhToan = Chuoi(boDoc,"TrangThaiThanhToan"),
        ThoiGianDat = (DateTime)boDoc["ThoiGianDat"], DiemDi = Chuoi(boDoc,"DiemDi"),
        DiemDen = Chuoi(boDoc,"DiemDen"), TenNhaXe = Chuoi(boDoc,"TenNhaXe"),
        GioKhoiHanh = (DateTime)boDoc["GioKhoiHanh"]
    };

    public List<NhaXe> LayDanhSachNhaXe() =>
        DocDanhSach("SELECT * FROM dbo.NhaXe ORDER BY TenNhaXe", AnhXaNhaXe);
    public List<TuyenDuong> LayDanhSachTuyen() =>
        DocDanhSach("SELECT * FROM dbo.TuyenDuong ORDER BY DiemDi,DiemDen", AnhXaTuyen);
    public List<TramDung> LayDanhSachTram(int? maTuyen = null) =>
        DocDanhSach("SELECT * FROM dbo.TramDung WHERE (@MaTuyen IS NULL OR MaTuyen=@MaTuyen) ORDER BY MaTuyen,ThuTu", AnhXaTram,
            ("@MaTuyen", maTuyen));
    public List<XeKhach> LayDanhSachXe() =>
        DocDanhSach(@"SELECT x.*,n.TenNhaXe FROM dbo.XeKhach x JOIN dbo.NhaXe n ON n.MaNhaXe=x.MaNhaXe ORDER BY x.MaXe DESC", AnhXaXe);
    public List<ChuyenXe> LayDanhSachChuyen() =>
        DocDanhSach(SqlLayChuyen + " ORDER BY c.GioKhoiHanh DESC", AnhXaChuyen);
    public ChuyenXe? LayChuyen(int maChuyen) =>
        DocDanhSach(SqlLayChuyen + " WHERE c.MaChuyen=@MaChuyen", AnhXaChuyen, ("@MaChuyen", maChuyen)).FirstOrDefault();

    public List<ChuyenXe> TimChuyen(string? diemDi, string? diemDen, DateTime? ngayDi) =>
        DocDanhSach(SqlLayChuyen + @"
             WHERE c.GioKhoiHanh>=SYSDATETIME() AND c.TrangThai='MoBan'
             AND (@DiemDi IS NULL OR t.DiemDi=@DiemDi)
             AND (@DiemDen IS NULL OR t.DiemDen=@DiemDen)
             AND (@NgayDi IS NULL OR (c.GioKhoiHanh>=@NgayDi AND c.GioKhoiHanh<DATEADD(DAY,1,@NgayDi)))
             ORDER BY c.GioKhoiHanh", AnhXaChuyen,
            ("@DiemDi", string.IsNullOrWhiteSpace(diemDi) ? null : diemDi.Trim()),
            ("@DiemDen", string.IsNullOrWhiteSpace(diemDen) ? null : diemDen.Trim()),
            ("@NgayDi", ngayDi?.Date));

    /// <summary>Chỉ các trạm được nhà xe vận hành chuyến cho phép mới xuất hiện ở giao diện.</summary>
    public List<TramDung> LayTramChoChuyen(int maChuyen, bool laDiemDon)
        => DocDanhSach(@"SELECT s.* FROM dbo.TramDung s
            JOIN dbo.ChuyenXe c ON c.MaTuyen=s.MaTuyen
            JOIN dbo.XeKhach x ON x.MaXe=c.MaXe
            WHERE c.MaChuyen=@MaChuyen
              AND (s.MaNhaXe IS NULL OR s.MaNhaXe=x.MaNhaXe)
              AND ((@LaDiemDon=1 AND s.LaDiemDon=1) OR (@LaDiemDon=0 AND s.LaDiemTra=1))
            ORDER BY s.PhutSauXuatBen,s.ThuTu",
            AnhXaTram,("@MaChuyen",maChuyen),("@LaDiemDon",laDiemDon));

    public List<TramDung> LayLoTrinhChuyen(int maChuyen) => DocDanhSach(@"
            SELECT s.* FROM dbo.TramDung s
            JOIN dbo.ChuyenXe c ON c.MaTuyen=s.MaTuyen
            JOIN dbo.XeKhach x ON x.MaXe=c.MaXe
            WHERE c.MaChuyen=@MaChuyen AND (s.MaNhaXe IS NULL OR s.MaNhaXe=x.MaNhaXe)
            ORDER BY s.PhutSauXuatBen,s.ThuTu",AnhXaTram,("@MaChuyen",maChuyen));

    public HashSet<string> LayGheDaDat(int maChuyen) =>
        DocDanhSach(@"SELECT MaGhe FROM dbo.VeXe
           WHERE MaChuyen=@MaChuyen AND TrangThaiThanhToan IN ('ChoThanhToan','DaThanhToan')",
            boDoc => Chuoi(boDoc,"MaGhe"), ("@MaChuyen",maChuyen))
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public TaiKhoan? LayTaiKhoan(string email) => DocDanhSach(
        "SELECT * FROM dbo.TaiKhoan WHERE Email=@Email",
        boDoc => new TaiKhoan {
            MaTaiKhoan=So(boDoc,"MaTaiKhoan"), HoTen=Chuoi(boDoc,"HoTen"),
            Email=Chuoi(boDoc,"Email"), MatKhauMaHoa=Chuoi(boDoc,"MatKhauMaHoa"),
            VaiTro=Chuoi(boDoc,"VaiTro")}, ("@Email",email)).FirstOrDefault();

    public int TaoTaiKhoan(TaiKhoan taiKhoan)
    {
        using var ketNoi = MoKetNoi();
        using var lenh = TaoLenh(ketNoi,@"
            INSERT INTO dbo.TaiKhoan(HoTen,Email,MatKhauMaHoa,VaiTro)
            OUTPUT INSERTED.MaTaiKhoan VALUES(@HoTen,@Email,@MatKhau,@VaiTro)",
            ("@HoTen",taiKhoan.HoTen),("@Email",taiKhoan.Email),
            ("@MatKhau",taiKhoan.MatKhauMaHoa),("@VaiTro",taiKhoan.VaiTro));
        return (int)lenh.ExecuteScalar()!;
    }

    public List<VeXe> LayVeCuaKhach(int maTaiKhoan) =>
        DocDanhSach(SqlLayVe + " WHERE v.MaTaiKhoan=@MaTaiKhoan ORDER BY v.ThoiGianDat DESC",
            AnhXaVe,("@MaTaiKhoan",maTaiKhoan));
    public List<VeXe> LayTatCaVe() =>
        DocDanhSach(SqlLayVe + " ORDER BY v.ThoiGianDat DESC", AnhXaVe);
    public VeXe? LayVe(int maVe) =>
        DocDanhSach(SqlLayVe + " WHERE v.MaVe=@MaVe", AnhXaVe,("@MaVe",maVe)).FirstOrDefault();

    /// <summary>Đặt nhiều ghế trong một giao dịch ACID. Khóa theo chuyến và kiểm tra hai trạm.</summary>
    public List<int> TaoNhieuVe(PhienDatVe phien, int maTaiKhoan, decimal giaMotGhe, string maNhom)
    {
        var dsGhe = phien.CacGhe.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (dsGhe.Count == 0 || dsGhe.Count > 8 || dsGhe.Count != phien.CacGhe.Count)
            throw new InvalidOperationException("Chỉ được đặt từ 1 đến 8 ghế khác nhau mỗi lượt.");
        if (giaMotGhe <= 0) throw new InvalidOperationException("Giá vé không hợp lệ.");
        using var ketNoi = MoKetNoi();
        using var giaoDich = ketNoi.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using (var kiemTraChuyen = TaoLenh(ketNoi,@"
                SELECT COUNT(*) FROM dbo.ChuyenXe c WITH (UPDLOCK,HOLDLOCK)
                JOIN dbo.XeKhach x ON x.MaXe=c.MaXe
                JOIN dbo.TramDung don ON don.MaTuyen=c.MaTuyen AND don.MaTram=@Don AND don.LaDiemDon=1
                  AND (don.MaNhaXe IS NULL OR don.MaNhaXe=x.MaNhaXe)
                JOIN dbo.TramDung tra ON tra.MaTuyen=c.MaTuyen AND tra.MaTram=@Tra AND tra.LaDiemTra=1
                  AND (tra.MaNhaXe IS NULL OR tra.MaNhaXe=x.MaNhaXe)
                WHERE c.MaChuyen=@Chuyen AND c.TrangThai='MoBan'
                  AND c.GioKhoiHanh>SYSDATETIME() AND don.PhutSauXuatBen < tra.PhutSauXuatBen",
                ("@Chuyen",phien.MaChuyen),("@Don",phien.MaTramDon),("@Tra",phien.MaTramTra)))
            {
                kiemTraChuyen.Transaction=giaoDich;
                if ((int)kiemTraChuyen.ExecuteScalar()! != 1)
                    throw new InvalidOperationException("Chuyến hoặc điểm đón/trả không còn hợp lệ.");
            }
            using (var kiemTraGhe = TaoLenh(ketNoi,@"
                SELECT MaGhe FROM dbo.VeXe WITH (UPDLOCK,HOLDLOCK)
                WHERE MaChuyen=@Chuyen AND TrangThaiThanhToan IN ('ChoThanhToan','DaThanhToan')",
                ("@Chuyen",phien.MaChuyen)))
            {
                kiemTraGhe.Transaction=giaoDich;
                using var boDoc=kiemTraGhe.ExecuteReader();
                var daDat=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                while(boDoc.Read()) daDat.Add(boDoc.GetString(0));
                if (dsGhe.Any(ghe=>daDat.Contains(ghe)))
                    throw new InvalidOperationException("Một trong các ghế vừa có người đặt. Hãy chọn lại.");
            }
            var ketQua=new List<int>();
            for (var i=0;i<dsGhe.Count;i++)
            {
                var maVe=$"{maNhom}-{i+1:00}";
                using var lenh = TaoLenh(ketNoi,@"
                    INSERT dbo.VeXe(MaDatCho,MaNhomDatCho,MaChuyen,MaTaiKhoan,
                        HoTenHanhKhach,SoDienThoai,MaGhe,MaTramDon,MaTramTra,GhiChuDon,SoTien,TrangThaiThanhToan)
                    OUTPUT INSERTED.MaVe
                    VALUES(@MaVe,@Nhom,@Chuyen,@TaiKhoan,@HoTen,@Sdt,@Ghe,@Don,@Tra,@GhiChu,@Gia,'ChoThanhToan')",
                    ("@MaVe",maVe),("@Nhom",maNhom),("@Chuyen",phien.MaChuyen),
                    ("@TaiKhoan",maTaiKhoan),("@HoTen",phien.HoTen),("@Sdt",phien.SoDienThoai),
                    ("@Ghe",dsGhe[i]),("@Don",phien.MaTramDon),("@Tra",phien.MaTramTra),
                    ("@GhiChu",phien.GhiChuDon),("@Gia",giaMotGhe));
                lenh.Transaction=giaoDich;
                ketQua.Add((int)lenh.ExecuteScalar()!);
            }
            giaoDich.Commit();
            return ketQua;
        }
        catch
        {
            giaoDich.Rollback();
            throw;
        }
    }

    public List<VeXe> LayVeTheoNhom(string maNhom, int maTaiKhoan) => DocDanhSach(
        SqlLayVe + " WHERE v.MaNhomDatCho=@MaNhom AND v.MaTaiKhoan=@MaTaiKhoan ORDER BY v.MaVe",
        AnhXaVe,("@MaNhom",maNhom),("@MaTaiKhoan",maTaiKhoan));

    public void CapNhatThanhToanNhieu(string maNhom,int maTaiKhoan,string trangThai) =>
        ThucThi(@"UPDATE dbo.VeXe SET TrangThaiThanhToan=@TrangThai
            WHERE MaNhomDatCho=@Nhom AND MaTaiKhoan=@TaiKhoan AND TrangThaiThanhToan='ChoThanhToan'",
            ("@TrangThai",trangThai),("@Nhom",maNhom),("@TaiKhoan",maTaiKhoan));

    public void CapNhatThanhToan(int maVe, string trangThai) =>
        ThucThi("UPDATE dbo.VeXe SET TrangThaiThanhToan=@TrangThai WHERE MaVe=@MaVe",
            ("@TrangThai",trangThai),("@MaVe",maVe));

    public List<BaoCaoTuyen> LayBaoCaoTheoTuyen(DateTime thangBaoCao) => DocDanhSach(@"
        SELECT t.DiemDi+N' → '+t.DiemDen AS TenTuyen,
            COUNT(v.MaVe) AS SoVe,
            CAST(COALESCE(SUM(CASE WHEN v.TrangThaiThanhToan='DaThanhToan' THEN v.SoTien ELSE 0 END),0) AS DECIMAL(18,2)) AS DoanhThu
        FROM dbo.TuyenDuong t LEFT JOIN dbo.ChuyenXe c ON c.MaTuyen=t.MaTuyen
        LEFT JOIN dbo.VeXe v ON v.MaChuyen=c.MaChuyen
          AND v.TrangThaiThanhToan<>'DaHuy'
          AND v.ThoiGianDat>=@TuNgay AND v.ThoiGianDat<@DenNgay
        GROUP BY t.MaTuyen,t.DiemDi,t.DiemDen
        ORDER BY SoVe DESC,DoanhThu DESC", boDoc => new BaoCaoTuyen {
            TenTuyen=Chuoi(boDoc,"TenTuyen"),SoVe=So(boDoc,"SoVe"),DoanhThu=Tien(boDoc,"DoanhThu")},
            ("@TuNgay",new DateTime(thangBaoCao.Year,thangBaoCao.Month,1)),
            ("@DenNgay",new DateTime(thangBaoCao.Year,thangBaoCao.Month,1).AddMonths(1)));

    // Quan tri: cac thao tac ghi deu qua tham so SQL, khong noi chuoi du lieu nguoi dung.
    public void LuuNhaXe(NhaXe nhaXe)
    {
        if (nhaXe.MaNhaXe == 0)
            ThucThi("INSERT dbo.NhaXe(TenNhaXe,SoDienThoai,MoTa,DangHopTac) VALUES(@Ten,@Sdt,@MoTa,@HopTac)",
                ("@Ten",nhaXe.TenNhaXe),("@Sdt",nhaXe.SoDienThoai),("@MoTa",nhaXe.MoTa),("@HopTac",nhaXe.DangHopTac));
        else
            ThucThi("UPDATE dbo.NhaXe SET TenNhaXe=@Ten,SoDienThoai=@Sdt,MoTa=@MoTa,DangHopTac=@HopTac WHERE MaNhaXe=@Id",
                ("@Ten",nhaXe.TenNhaXe),("@Sdt",nhaXe.SoDienThoai),("@MoTa",nhaXe.MoTa),("@HopTac",nhaXe.DangHopTac),("@Id",nhaXe.MaNhaXe));
    }
    public void LuuTuyen(TuyenDuong tuyen)
    {
        if (tuyen.MaTuyen == 0)
            ThucThi("INSERT dbo.TuyenDuong(DiemDi,DiemDen,QuangDuongKm) VALUES(@Di,@Den,@Km)",
                ("@Di",tuyen.DiemDi),("@Den",tuyen.DiemDen),("@Km",tuyen.QuangDuongKm));
        else
            ThucThi("UPDATE dbo.TuyenDuong SET DiemDi=@Di,DiemDen=@Den,QuangDuongKm=@Km WHERE MaTuyen=@Id",
                ("@Di",tuyen.DiemDi),("@Den",tuyen.DiemDen),("@Km",tuyen.QuangDuongKm),("@Id",tuyen.MaTuyen));
    }
    public void LuuTram(TramDung tram)
    {
        if (tram.MaTram == 0)
            ThucThi("INSERT dbo.TramDung(MaTuyen,TenTram,DiaChi,ThuTu,LaDiemDon,LaDiemTra,MaNhaXe,PhutSauXuatBen) VALUES(@Tuyen,@Ten,@DiaChi,@ThuTu,@Don,@Tra,@NhaXe,@Phut)",
                ("@Tuyen",tram.MaTuyen),("@Ten",tram.TenTram),("@DiaChi",tram.DiaChi),("@ThuTu",tram.ThuTu),("@Don",tram.LaDiemDon),("@Tra",tram.LaDiemTra),("@NhaXe",tram.MaNhaXe),("@Phut",tram.PhutSauXuatBen));
        else
            ThucThi("UPDATE dbo.TramDung SET MaTuyen=@Tuyen,TenTram=@Ten,DiaChi=@DiaChi,ThuTu=@ThuTu,LaDiemDon=@Don,LaDiemTra=@Tra,MaNhaXe=@NhaXe,PhutSauXuatBen=@Phut WHERE MaTram=@Id",
                ("@Tuyen",tram.MaTuyen),("@Ten",tram.TenTram),("@DiaChi",tram.DiaChi),("@ThuTu",tram.ThuTu),("@Don",tram.LaDiemDon),("@Tra",tram.LaDiemTra),("@NhaXe",tram.MaNhaXe),("@Phut",tram.PhutSauXuatBen),("@Id",tram.MaTram));
    }
    public void LuuXe(XeKhach xe)
    {
        if (xe.MaXe == 0)
            ThucThi("INSERT dbo.XeKhach(MaNhaXe,BienSo,LoaiXe,SoGhe) VALUES(@NhaXe,@BienSo,@LoaiXe,@SoGhe)",
                ("@NhaXe",xe.MaNhaXe),("@BienSo",xe.BienSo),("@LoaiXe",xe.LoaiXe),("@SoGhe",xe.SoGhe));
        else
            ThucThi("UPDATE dbo.XeKhach SET MaNhaXe=@NhaXe,BienSo=@BienSo,LoaiXe=@LoaiXe,SoGhe=@SoGhe WHERE MaXe=@Id",
                ("@NhaXe",xe.MaNhaXe),("@BienSo",xe.BienSo),("@LoaiXe",xe.LoaiXe),("@SoGhe",xe.SoGhe),("@Id",xe.MaXe));
    }
    public void LuuChuyen(ChuyenXe chuyen)
    {
        if (chuyen.MaChuyen == 0)
            ThucThi("INSERT dbo.ChuyenXe(MaTuyen,MaXe,GioKhoiHanh,GioDenDuKien,GiaCoBan,TrangThai) VALUES(@Tuyen,@Xe,@Gio,@Den,@Gia,@TrangThai)",
                ("@Tuyen",chuyen.MaTuyen),("@Xe",chuyen.MaXe),("@Gio",chuyen.GioKhoiHanh),("@Den",chuyen.GioDenDuKien),("@Gia",chuyen.GiaCoBan),("@TrangThai",chuyen.TrangThai));
        else
            ThucThi("UPDATE dbo.ChuyenXe SET MaTuyen=@Tuyen,MaXe=@Xe,GioKhoiHanh=@Gio,GioDenDuKien=@Den,GiaCoBan=@Gia,TrangThai=@TrangThai WHERE MaChuyen=@Id",
                ("@Tuyen",chuyen.MaTuyen),("@Xe",chuyen.MaXe),("@Gio",chuyen.GioKhoiHanh),("@Den",chuyen.GioDenDuKien),("@Gia",chuyen.GiaCoBan),("@TrangThai",chuyen.TrangThai),("@Id",chuyen.MaChuyen));
    }
    private const string SqlLayBaoCao = @"
        SELECT b.*,c.GioKhoiHanh,t.DiemDi,t.DiemDen,x.BienSo,n.TenNhaXe,
            a.HoTen AS HoTenNguoiBao,v.SoDienThoai AS SoDienThoaiNguoiBao
        FROM dbo.BaoCaoKhan b
        JOIN dbo.ChuyenXe c ON c.MaChuyen=b.MaChuyen
        JOIN dbo.TuyenDuong t ON t.MaTuyen=c.MaTuyen
        JOIN dbo.XeKhach x ON x.MaXe=c.MaXe
        JOIN dbo.NhaXe n ON n.MaNhaXe=x.MaNhaXe
        JOIN dbo.TaiKhoan a ON a.MaTaiKhoan=b.MaTaiKhoan
        JOIN dbo.VeXe v ON v.MaVe=b.MaVe";

    private static BaoCaoKhan AnhXaBaoCao(SqlDataReader boDoc) => new()
    {
        MaBaoCao=So(boDoc,"MaBaoCao"), MaVe=So(boDoc,"MaVe"),
        MaChuyen=So(boDoc,"MaChuyen"), MaTaiKhoan=So(boDoc,"MaTaiKhoan"),
        MoTa=Chuoi(boDoc,"MoTa"), ViTriThongBao=Chuoi(boDoc,"ViTriThongBao"),
        TrangThai=Chuoi(boDoc,"TrangThai"), ThoiGianBao=(DateTime)boDoc["ThoiGianBao"],
        ThoiGianXuLy=boDoc["ThoiGianXuLy"] is DBNull ? null : (DateTime)boDoc["ThoiGianXuLy"],
        GhiChuXuLy=Chuoi(boDoc,"GhiChuXuLy"), TenNhaXe=Chuoi(boDoc,"TenNhaXe"),
        BienSo=Chuoi(boDoc,"BienSo"), DiemDi=Chuoi(boDoc,"DiemDi"),
        DiemDen=Chuoi(boDoc,"DiemDen"), HoTenNguoiBao=Chuoi(boDoc,"HoTenNguoiBao"),
        SoDienThoaiNguoiBao=Chuoi(boDoc,"SoDienThoaiNguoiBao")
    };

    public int DemBaoCaoKhanChuaXuLy() => DocDanhSach(@"
        SELECT COUNT(*) AS SoLuong FROM dbo.BaoCaoKhan WHERE TrangThai<>'DaXuLy'",
        boDoc=>So(boDoc,"SoLuong")).FirstOrDefault();

    public List<BaoCaoKhan> LayBaoCaoKhan() => DocDanhSach(
        SqlLayBaoCao+" ORDER BY CASE b.TrangThai WHEN 'Moi' THEN 0 WHEN 'DangXuLy' THEN 1 ELSE 2 END, b.ThoiGianBao DESC",
        AnhXaBaoCao);

    public void GuiBaoCaoKhan(int maVe,int maTaiKhoan,string moTa,string viTri)
    {
        using var ketNoi=MoKetNoi();
        using var lenh=TaoLenh(ketNoi,@"
            INSERT dbo.BaoCaoKhan(MaVe,MaChuyen,MaTaiKhoan,MoTa,ViTriThongBao)
            SELECT v.MaVe,v.MaChuyen,v.MaTaiKhoan,@MoTa,@ViTri
            FROM dbo.VeXe v
            WHERE v.MaVe=@MaVe AND v.MaTaiKhoan=@MaTaiKhoan
              AND v.TrangThaiThanhToan<>'DaHuy'
              AND NOT EXISTS(SELECT 1 FROM dbo.BaoCaoKhan b
                WHERE b.MaVe=v.MaVe AND b.MaTaiKhoan=@MaTaiKhoan
                  AND b.ThoiGianBao>DATEADD(MINUTE,-2,SYSDATETIME()));
            SELECT @@ROWCOUNT;",
            ("@MaVe",maVe),("@MaTaiKhoan",maTaiKhoan),
            ("@MoTa",moTa),("@ViTri",viTri));
        if ((int)lenh.ExecuteScalar()! == 0)
            throw new InvalidOperationException("Không thể gửi báo cáo hoặc bạn vừa gửi báo cáo trong 2 phút gần đây.");
    }

    public void XuLyBaoCaoKhan(int maBaoCao,string trangThai,string ghiChu)
    {
        if (trangThai is not ("DangXuLy" or "DaXuLy"))
            throw new ArgumentException("Trạng thái xử lý không hợp lệ.");
        ThucThi(@"UPDATE dbo.BaoCaoKhan SET TrangThai=@TrangThai,GhiChuXuLy=@GhiChu,
            ThoiGianXuLy=CASE WHEN @TrangThai='DaXuLy' THEN SYSDATETIME() ELSE NULL END
            WHERE MaBaoCao=@MaBaoCao",
            ("@TrangThai",trangThai),("@GhiChu",ghiChu),("@MaBaoCao",maBaoCao));
    }

    public VeXe? LayVeTheoMaDatCho(string maDatCho) =>
        DocDanhSach(SqlLayVe + " WHERE v.MaDatCho=@MaDatCho", AnhXaVe, ("@MaDatCho", maDatCho.Trim())).FirstOrDefault();

    public (int SoThem, int SoCapNhat) DongBoNhaXeTuXml(List<NhaXe> danhSach)
    {
        using var ketNoi = MoKetNoi();
        using var giaoDich = ketNoi.BeginTransaction();
        var soThem = 0;
        var soCapNhat = 0;
        try
        {
            foreach (var item in danhSach)
            {
                if (string.IsNullOrWhiteSpace(item.TenNhaXe))
                    throw new InvalidOperationException("Tên nhà xe trong XML không được rỗng.");

                var daCapNhat = false;
                if (item.MaNhaXe > 0)
                {
                    using var ktId = TaoLenh(ketNoi, "SELECT COUNT(*) FROM dbo.NhaXe WHERE MaNhaXe=@Id", ("@Id", item.MaNhaXe));
                    ktId.Transaction = giaoDich;
                    if (Convert.ToInt32(ktId.ExecuteScalar()) > 0)
                    {
                        using var capNhat = TaoLenh(ketNoi, @"
                            UPDATE dbo.NhaXe SET TenNhaXe=@Ten, SoDienThoai=@Sdt, MoTa=@MoTa, DangHopTac=@HopTac
                            WHERE MaNhaXe=@Id",
                            ("@Ten", item.TenNhaXe.Trim()), ("@Sdt", item.SoDienThoai.Trim()),
                            ("@MoTa", item.MoTa.Trim()), ("@HopTac", item.DangHopTac), ("@Id", item.MaNhaXe));
                        capNhat.Transaction = giaoDich;
                        capNhat.ExecuteNonQuery();
                        soCapNhat++;
                        daCapNhat = true;
                    }
                }

                if (!daCapNhat)
                {
                    using var ktTen = TaoLenh(ketNoi, "SELECT TOP 1 MaNhaXe FROM dbo.NhaXe WHERE TenNhaXe=@Ten", ("@Ten", item.TenNhaXe.Trim()));
                    ktTen.Transaction = giaoDich;
                    var maTonTai = ktTen.ExecuteScalar();
                    if (maTonTai is not null && maTonTai is not DBNull)
                    {
                        using var capNhat = TaoLenh(ketNoi, @"
                            UPDATE dbo.NhaXe SET SoDienThoai=@Sdt, MoTa=@MoTa, DangHopTac=@HopTac
                            WHERE MaNhaXe=@Id",
                            ("@Sdt", item.SoDienThoai.Trim()), ("@MoTa", item.MoTa.Trim()),
                            ("@HopTac", item.DangHopTac), ("@Id", Convert.ToInt32(maTonTai)));
                        capNhat.Transaction = giaoDich;
                        capNhat.ExecuteNonQuery();
                        soCapNhat++;
                    }
                    else
                    {
                        using var themMoi = TaoLenh(ketNoi, @"
                            INSERT INTO dbo.NhaXe(TenNhaXe, SoDienThoai, MoTa, DangHopTac)
                            VALUES(@Ten, @Sdt, @MoTa, @HopTac)",
                            ("@Ten", item.TenNhaXe.Trim()), ("@Sdt", item.SoDienThoai.Trim()),
                            ("@MoTa", item.MoTa.Trim()), ("@HopTac", item.DangHopTac));
                        themMoi.Transaction = giaoDich;
                        themMoi.ExecuteNonQuery();
                        soThem++;
                    }
                }
            }
            giaoDich.Commit();
            return (soThem, soCapNhat);
        }
        catch
        {
            giaoDich.Rollback();
            throw;
        }
    }

    public (int SoThem, int SoCapNhat) DongBoTuyenTuXml(List<TuyenDuong> danhSach)
    {
        using var ketNoi = MoKetNoi();
        using var giaoDich = ketNoi.BeginTransaction();
        var soThem = 0;
        var soCapNhat = 0;
        try
        {
            foreach (var item in danhSach)
            {
                if (string.IsNullOrWhiteSpace(item.DiemDi) || string.IsNullOrWhiteSpace(item.DiemDen) ||
                    string.Equals(item.DiemDi.Trim(), item.DiemDen.Trim(), StringComparison.OrdinalIgnoreCase) ||
                    item.QuangDuongKm <= 0)
                    throw new InvalidOperationException("Dữ liệu tuyến đường trong XML chưa hợp lệ.");

                var diemDi = item.DiemDi.Trim();
                var diemDen = item.DiemDen.Trim();

                using var ktCap = TaoLenh(ketNoi,
                    "SELECT TOP 1 MaTuyen FROM dbo.TuyenDuong WHERE DiemDi=@Di AND DiemDen=@Den",
                    ("@Di", diemDi), ("@Den", diemDen));
                ktCap.Transaction = giaoDich;
                var maTheoCap = ktCap.ExecuteScalar();

                if (item.MaTuyen > 0)
                {
                    using var ktId = TaoLenh(ketNoi, "SELECT COUNT(*) FROM dbo.TuyenDuong WHERE MaTuyen=@Id", ("@Id", item.MaTuyen));
                    ktId.Transaction = giaoDich;
                    if (Convert.ToInt32(ktId.ExecuteScalar()) > 0)
                    {
                        if (maTheoCap is not null && maTheoCap is not DBNull && Convert.ToInt32(maTheoCap) != item.MaTuyen)
                            throw new InvalidOperationException($"Tuyến {diemDi} → {diemDen} bị trùng với mã tuyến khác trong CSDL.");

                        using var capNhat = TaoLenh(ketNoi,
                            "UPDATE dbo.TuyenDuong SET DiemDi=@Di, DiemDen=@Den, QuangDuongKm=@Km WHERE MaTuyen=@Id",
                            ("@Di", diemDi), ("@Den", diemDen), ("@Km", item.QuangDuongKm), ("@Id", item.MaTuyen));
                        capNhat.Transaction = giaoDich;
                        capNhat.ExecuteNonQuery();
                        soCapNhat++;
                        continue;
                    }
                }

                if (maTheoCap is not null && maTheoCap is not DBNull)
                {
                    using var capNhat = TaoLenh(ketNoi,
                        "UPDATE dbo.TuyenDuong SET QuangDuongKm=@Km WHERE MaTuyen=@Id",
                        ("@Km", item.QuangDuongKm), ("@Id", Convert.ToInt32(maTheoCap)));
                    capNhat.Transaction = giaoDich;
                    capNhat.ExecuteNonQuery();
                    soCapNhat++;
                }
                else
                {
                    using var themMoi = TaoLenh(ketNoi,
                        "INSERT INTO dbo.TuyenDuong(DiemDi, DiemDen, QuangDuongKm) VALUES(@Di, @Den, @Km)",
                        ("@Di", diemDi), ("@Den", diemDen), ("@Km", item.QuangDuongKm));
                    themMoi.Transaction = giaoDich;
                    themMoi.ExecuteNonQuery();
                    soThem++;
                }
            }
            giaoDich.Commit();
            return (soThem, soCapNhat);
        }
        catch
        {
            giaoDich.Rollback();
            throw;
        }
    }
}
