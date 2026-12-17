-- DGVeRe - SQL Server / SSMS | Có thể chạy lại, không xóa bảng hoặc dữ liệu cũ
-- Sử dụng tài khoản SQL có quyền CREATE DATABASE, CREATE TABLE.
IF DB_ID(N'DGVeRe') IS NULL CREATE DATABASE DGVeRe;
GO
USE DGVeRe;
GO

IF OBJECT_ID(N'dbo.NhaXe',N'U') IS NULL
CREATE TABLE dbo.NhaXe (
    MaNhaXe INT IDENTITY(1,1) PRIMARY KEY,
    TenNhaXe NVARCHAR(120) NOT NULL,
    SoDienThoai VARCHAR(20) NOT NULL DEFAULT '',
    MoTa NVARCHAR(300) NOT NULL DEFAULT N'',
    DangHopTac BIT NOT NULL DEFAULT 1
);
GO
IF OBJECT_ID(N'dbo.TuyenDuong',N'U') IS NULL
CREATE TABLE dbo.TuyenDuong (
    MaTuyen INT IDENTITY(1,1) PRIMARY KEY,
    DiemDi NVARCHAR(100) NOT NULL,
    DiemDen NVARCHAR(100) NOT NULL,
    QuangDuongKm INT NOT NULL CHECK (QuangDuongKm>0),
    CONSTRAINT UQ_Tuyen UNIQUE(DiemDi,DiemDen)
);
GO
IF OBJECT_ID(N'dbo.XeKhach',N'U') IS NULL
CREATE TABLE dbo.XeKhach (
    MaXe INT IDENTITY(1,1) PRIMARY KEY,
    MaNhaXe INT NOT NULL REFERENCES dbo.NhaXe(MaNhaXe),
    BienSo VARCHAR(25) NOT NULL UNIQUE,
    LoaiXe NVARCHAR(90) NOT NULL,
    SoGhe INT NOT NULL CHECK (SoGhe IN (8,12,16))
);
GO
IF OBJECT_ID(N'dbo.TramDung',N'U') IS NULL
CREATE TABLE dbo.TramDung (
    MaTram INT IDENTITY(1,1) PRIMARY KEY,
    MaTuyen INT NOT NULL REFERENCES dbo.TuyenDuong(MaTuyen),
    TenTram NVARCHAR(150) NOT NULL,
    DiaChi NVARCHAR(220) NOT NULL DEFAULT N'',
    ThuTu INT NOT NULL DEFAULT 1,
    LaDiemDon BIT NOT NULL DEFAULT 1,
    LaDiemTra BIT NOT NULL DEFAULT 0,
    MaNhaXe INT NULL REFERENCES dbo.NhaXe(MaNhaXe),
    PhutSauXuatBen INT NOT NULL DEFAULT 0
);
GO
IF OBJECT_ID(N'dbo.ChuyenXe',N'U') IS NULL
CREATE TABLE dbo.ChuyenXe (
    MaChuyen INT IDENTITY(1,1) PRIMARY KEY,
    MaTuyen INT NOT NULL REFERENCES dbo.TuyenDuong(MaTuyen),
    MaXe INT NOT NULL REFERENCES dbo.XeKhach(MaXe),
    GioKhoiHanh DATETIME2(0) NOT NULL,
    GioDenDuKien DATETIME2(0) NULL,
    GiaCoBan DECIMAL(18,2) NOT NULL CHECK (GiaCoBan>0),
    TrangThai VARCHAR(20) NOT NULL DEFAULT 'MoBan'
);
GO
IF OBJECT_ID(N'dbo.TaiKhoan',N'U') IS NULL
CREATE TABLE dbo.TaiKhoan (
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(130) NOT NULL,
    Email VARCHAR(250) NOT NULL UNIQUE,
    MatKhauMaHoa VARCHAR(255) NOT NULL,
    VaiTro VARCHAR(20) NOT NULL DEFAULT 'KhachHang'
);
GO
IF OBJECT_ID(N'dbo.VeXe',N'U') IS NULL
CREATE TABLE dbo.VeXe (
    MaVe INT IDENTITY(1,1) PRIMARY KEY,
    MaDatCho VARCHAR(40) NOT NULL UNIQUE,
    MaNhomDatCho VARCHAR(40) NULL,
    MaChuyen INT NOT NULL REFERENCES dbo.ChuyenXe(MaChuyen),
    MaTaiKhoan INT NOT NULL REFERENCES dbo.TaiKhoan(MaTaiKhoan),
    HoTenHanhKhach NVARCHAR(120) NOT NULL,
    SoDienThoai VARCHAR(20) NOT NULL,
    MaGhe VARCHAR(10) NOT NULL,
    MaTramDon INT NOT NULL REFERENCES dbo.TramDung(MaTram),
    MaTramTra INT NULL REFERENCES dbo.TramDung(MaTram),
    GhiChuDon NVARCHAR(300) NOT NULL DEFAULT N'',
    SoTien DECIMAL(18,2) NOT NULL CHECK (SoTien>=0),
    TrangThaiThanhToan VARCHAR(30) NOT NULL DEFAULT 'ChoThanhToan',
    ThoiGianDat DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_VeXe_ChuyenGhe' AND object_id=OBJECT_ID('dbo.VeXe'))
    CREATE INDEX IX_VeXe_ChuyenGhe ON dbo.VeXe(MaChuyen,MaGhe,TrangThaiThanhToan);
GO

-- BỔ SUNG CỘT KHI NÂNG CẤP DATABASE CŨ (không xóa vé đã đặt).
IF COL_LENGTH('dbo.TramDung','LaDiemTra') IS NULL
    ALTER TABLE dbo.TramDung ADD LaDiemTra BIT NOT NULL CONSTRAINT DF_TramDung_LaDiemTra DEFAULT 0;
IF COL_LENGTH('dbo.TramDung','MaNhaXe') IS NULL
    ALTER TABLE dbo.TramDung ADD MaNhaXe INT NULL REFERENCES dbo.NhaXe(MaNhaXe);
IF COL_LENGTH('dbo.TramDung','PhutSauXuatBen') IS NULL
    ALTER TABLE dbo.TramDung ADD PhutSauXuatBen INT NOT NULL CONSTRAINT DF_TramDung_Phut DEFAULT 0;
IF COL_LENGTH('dbo.ChuyenXe','GioDenDuKien') IS NULL
    ALTER TABLE dbo.ChuyenXe ADD GioDenDuKien DATETIME2(0) NULL;
IF COL_LENGTH('dbo.VeXe','MaTramTra') IS NULL
    ALTER TABLE dbo.VeXe ADD MaTramTra INT NULL REFERENCES dbo.TramDung(MaTram);
IF COL_LENGTH('dbo.VeXe','MaNhomDatCho') IS NULL
    ALTER TABLE dbo.VeXe ADD MaNhomDatCho VARCHAR(40) NULL;
GO

-- Dữ liệu cũ vẫn được giữ; dự tính giờ đến theo khoảng cách để ADMIN có thể cập nhật lại.
UPDATE c SET GioDenDuKien=DATEADD(MINUTE,
    CASE WHEN t.QuangDuongKm<45 THEN 60
         ELSE CAST(CEILING(t.QuangDuongKm*60.0/45.0) AS INT) END,
    c.GioKhoiHanh)
FROM dbo.ChuyenXe c JOIN dbo.TuyenDuong t ON t.MaTuyen=c.MaTuyen
WHERE c.GioDenDuKien IS NULL;
UPDATE dbo.VeXe SET MaNhomDatCho=MaDatCho WHERE MaNhomDatCho IS NULL;
GO

-- Báo cáo khẩn cấp do khách gửi, có trạng thái để nhân viên xử lý.
IF OBJECT_ID(N'dbo.BaoCaoKhan',N'U') IS NULL
CREATE TABLE dbo.BaoCaoKhan (
    MaBaoCao INT IDENTITY(1,1) PRIMARY KEY,
    MaVe INT NOT NULL REFERENCES dbo.VeXe(MaVe),
    MaChuyen INT NOT NULL REFERENCES dbo.ChuyenXe(MaChuyen),
    MaTaiKhoan INT NOT NULL REFERENCES dbo.TaiKhoan(MaTaiKhoan),
    MoTa NVARCHAR(800) NOT NULL,
    ViTriThongBao NVARCHAR(240) NOT NULL DEFAULT N'',
    TrangThai VARCHAR(20) NOT NULL DEFAULT 'Moi'
       CHECK (TrangThai IN ('Moi','DangXuLy','DaXuLy')),
    ThoiGianBao DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    ThoiGianXuLy DATETIME2(0) NULL,
    GhiChuXuLy NVARCHAR(600) NOT NULL DEFAULT N''
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_BaoCaoKhan_TrangThai' AND object_id=OBJECT_ID('dbo.BaoCaoKhan'))
    CREATE INDEX IX_BaoCaoKhan_TrangThai ON dbo.BaoCaoKhan(TrangThai,ThoiGianBao DESC);
GO
-- Khóa chỗ không cho hai đơn còn hiệu lực chiếm một ghế (an toàn trong đồng thời).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_VeXe_GheDangGiu' AND object_id=OBJECT_ID('dbo.VeXe'))
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.VeXe WHERE TrangThaiThanhToan IN ('ChoThanhToan','DaThanhToan')
        GROUP BY MaChuyen,MaGhe HAVING COUNT(*)>1)
        PRINT N'Có ghế trùng trên vé cũ: cần xử lý trước khi tạo chỉ mục UNIQUE.';
    ELSE
        CREATE UNIQUE INDEX UX_VeXe_GheDangGiu ON dbo.VeXe(MaChuyen,MaGhe)
          WHERE TrangThaiThanhToan IN ('ChoThanhToan','DaThanhToan');
END;
GO

-- 1. Tai khoan mau. Mat khau la PBKDF2-SHA256 co salt.
IF NOT EXISTS(SELECT 1 FROM dbo.TaiKhoan WHERE Email='admin@dgvere.vn')
 INSERT dbo.TaiKhoan(HoTen,Email,MatKhauMaHoa,VaiTro)
 VALUES(N'Quản trị DGVeRe','admin@dgvere.vn','pbkdf2$150000$1DP6+dlfFYWpdMMWKLO64g==$Zfbx8pC4I0HJxqxPkX97PIToUTMU5FOcv2P2RVDxqr0=','QuanTri');
IF NOT EXISTS(SELECT 1 FROM dbo.TaiKhoan WHERE Email='khach@dgvere.vn')
 INSERT dbo.TaiKhoan(HoTen,Email,MatKhauMaHoa,VaiTro)
 VALUES(N'Khách hàng mẫu','khach@dgvere.vn','pbkdf2$150000$aEagWKmJGsaFiCHRijU1ig==$5C7wJU8EWgdYq6zsaOy/VNDyxZRd4L81g7qXW9wEUrE=','KhachHang');

-- 2. Nha xe hop tac minh hoa, khong phai thong tin doi tac thuc te.
IF NOT EXISTS(SELECT 1 FROM dbo.NhaXe WHERE TenNhaXe=N'DG Express')
 INSERT dbo.NhaXe(TenNhaXe,SoDienThoai,MoTa) VALUES(N'DG Express','0900000001',N'Nhà xe minh họa · ghế ngồi chất lượng cao');
IF NOT EXISTS(SELECT 1 FROM dbo.NhaXe WHERE TenNhaXe=N'Bình Minh Bus')
 INSERT dbo.NhaXe(TenNhaXe,SoDienThoai,MoTa) VALUES(N'Bình Minh Bus','0900000002',N'Nhà xe minh họa · phục vụ tuyến miền Trung');
IF NOT EXISTS(SELECT 1 FROM dbo.NhaXe WHERE TenNhaXe=N'Hải Vân Travel')
 INSERT dbo.NhaXe(TenNhaXe,SoDienThoai,MoTa) VALUES(N'Hải Vân Travel','0900000003',N'Nhà xe minh họa · ghế nằm và ghế ngồi');
IF NOT EXISTS(SELECT 1 FROM dbo.NhaXe WHERE TenNhaXe=N'Phương Nam Coach')
 INSERT dbo.NhaXe(TenNhaXe,SoDienThoai,MoTa) VALUES(N'Phương Nam Coach','0900000004',N'Nhà xe minh họa · nhiều khung giờ');

-- 3. Tuyen duong.
IF NOT EXISTS(SELECT 1 FROM dbo.TuyenDuong WHERE DiemDi=N'Đà Nẵng' AND DiemDen=N'Huế')
 INSERT dbo.TuyenDuong(DiemDi,DiemDen,QuangDuongKm) VALUES(N'Đà Nẵng',N'Huế',100);
IF NOT EXISTS(SELECT 1 FROM dbo.TuyenDuong WHERE DiemDi=N'Huế' AND DiemDen=N'Đà Nẵng')
 INSERT dbo.TuyenDuong(DiemDi,DiemDen,QuangDuongKm) VALUES(N'Huế',N'Đà Nẵng',100);
IF NOT EXISTS(SELECT 1 FROM dbo.TuyenDuong WHERE DiemDi=N'Đà Nẵng' AND DiemDen=N'Hà Tĩnh')
 INSERT dbo.TuyenDuong(DiemDi,DiemDen,QuangDuongKm) VALUES(N'Đà Nẵng',N'Hà Tĩnh',390);
IF NOT EXISTS(SELECT 1 FROM dbo.TuyenDuong WHERE DiemDi=N'Huế' AND DiemDen=N'Quảng Trị')
 INSERT dbo.TuyenDuong(DiemDi,DiemDen,QuangDuongKm) VALUES(N'Huế',N'Quảng Trị',67);
IF NOT EXISTS(SELECT 1 FROM dbo.TuyenDuong WHERE DiemDi=N'Đà Nẵng' AND DiemDen=N'Quảng Ngãi')
 INSERT dbo.TuyenDuong(DiemDi,DiemDen,QuangDuongKm) VALUES(N'Đà Nẵng',N'Quảng Ngãi',135);
IF NOT EXISTS(SELECT 1 FROM dbo.TuyenDuong WHERE DiemDi=N'Hà Tĩnh' AND DiemDen=N'Đà Nẵng')
 INSERT dbo.TuyenDuong(DiemDi,DiemDen,QuangDuongKm) VALUES(N'Hà Tĩnh',N'Đà Nẵng',390);

-- 4. Xe khach (8/12/16 ghe; so do goc duoc khai bao o SoDoGhe.xml).
DECLARE @NhaXe1 INT=(SELECT TOP 1 MaNhaXe FROM dbo.NhaXe WHERE TenNhaXe=N'DG Express');
DECLARE @NhaXe2 INT=(SELECT TOP 1 MaNhaXe FROM dbo.NhaXe WHERE TenNhaXe=N'Bình Minh Bus');
DECLARE @NhaXe3 INT=(SELECT TOP 1 MaNhaXe FROM dbo.NhaXe WHERE TenNhaXe=N'Hải Vân Travel');
DECLARE @NhaXe4 INT=(SELECT TOP 1 MaNhaXe FROM dbo.NhaXe WHERE TenNhaXe=N'Phương Nam Coach');
IF NOT EXISTS(SELECT 1 FROM dbo.XeKhach WHERE BienSo='43B-101.01')
 INSERT dbo.XeKhach(MaNhaXe,BienSo,LoaiXe,SoGhe) VALUES(@NhaXe1,'43B-101.01',N'Ghế ngồi 12 chỗ',12);
IF NOT EXISTS(SELECT 1 FROM dbo.XeKhach WHERE BienSo='75B-202.02')
 INSERT dbo.XeKhach(MaNhaXe,BienSo,LoaiXe,SoGhe) VALUES(@NhaXe2,'75B-202.02',N'Ghế ngồi 8 chỗ',8);
IF NOT EXISTS(SELECT 1 FROM dbo.XeKhach WHERE BienSo='43B-303.03')
 INSERT dbo.XeKhach(MaNhaXe,BienSo,LoaiXe,SoGhe) VALUES(@NhaXe3,'43B-303.03',N'Ghế nằm 16 chỗ',16);
IF NOT EXISTS(SELECT 1 FROM dbo.XeKhach WHERE BienSo='74B-404.04')
 INSERT dbo.XeKhach(MaNhaXe,BienSo,LoaiXe,SoGhe) VALUES(@NhaXe4,'74B-404.04',N'Ghế ngồi 12 chỗ',12);
GO

-- 5. Diem don: moi tuyen 2 diem minh hoa.
INSERT dbo.TramDung(MaTuyen,TenTram,DiaChi,ThuTu,LaDiemDon)
SELECT t.MaTuyen,N'Bến xe '+t.DiemDi,N'Khu vực trung tâm '+t.DiemDi,1,1
FROM dbo.TuyenDuong t
WHERE NOT EXISTS(SELECT 1 FROM dbo.TramDung s WHERE s.MaTuyen=t.MaTuyen AND s.ThuTu=1);
INSERT dbo.TramDung(MaTuyen,TenTram,DiaChi,ThuTu,LaDiemDon)
SELECT t.MaTuyen,N'Điểm đón trung tâm '+t.DiemDi,N'Điểm đón nội thành '+t.DiemDi,2,1
FROM dbo.TuyenDuong t
WHERE NOT EXISTS(SELECT 1 FROM dbo.TramDung s WHERE s.MaTuyen=t.MaTuyen AND s.ThuTu=2);
GO

-- Điểm đón bổ sung: cây xăng. Điểm trả tại bến xe hoặc trung tâm điểm đến.
INSERT dbo.TramDung(MaTuyen,TenTram,DiaChi,ThuTu,LaDiemDon,LaDiemTra,PhutSauXuatBen)
SELECT t.MaTuyen,N'Cây xăng trung tâm '+t.DiemDi,
       N'Khu vực gần trung tâm '+t.DiemDi,3,1,0,15
FROM dbo.TuyenDuong t
WHERE NOT EXISTS(SELECT 1 FROM dbo.TramDung s WHERE s.MaTuyen=t.MaTuyen AND s.ThuTu=3);
INSERT dbo.TramDung(MaTuyen,TenTram,DiaChi,ThuTu,LaDiemDon,LaDiemTra,PhutSauXuatBen)
SELECT t.MaTuyen,N'Bến xe '+t.DiemDen,
       N'Khu vực bến xe '+t.DiemDen,10,0,1,
       CASE WHEN t.QuangDuongKm<45 THEN 60 ELSE CAST(CEILING(t.QuangDuongKm*60.0/45.0) AS INT) END
FROM dbo.TuyenDuong t
WHERE NOT EXISTS(SELECT 1 FROM dbo.TramDung s WHERE s.MaTuyen=t.MaTuyen AND s.ThuTu=10);
INSERT dbo.TramDung(MaTuyen,TenTram,DiaChi,ThuTu,LaDiemDon,LaDiemTra,PhutSauXuatBen)
SELECT t.MaTuyen,N'Điểm trả trung tâm '+t.DiemDen,
       N'Trung tâm '+t.DiemDen,11,0,1,
       CASE WHEN t.QuangDuongKm<45 THEN 50 ELSE CAST(CEILING(t.QuangDuongKm*60.0/45.0)-10 AS INT) END
FROM dbo.TuyenDuong t
WHERE NOT EXISTS(SELECT 1 FROM dbo.TramDung s WHERE s.MaTuyen=t.MaTuyen AND s.ThuTu=11);
-- Với dữ liệu cũ, các trạm 1/2 là điểm đón. Trạm 10/11 là điểm trả.
UPDATE dbo.TramDung SET PhutSauXuatBen=15 WHERE ThuTu=2 AND PhutSauXuatBen=0;
GO

-- 6. Lich chay tuong lai (7 ngay, 6 tuyen/ngay).
DECLARE @Ngay INT=1;
WHILE @Ngay<=7
BEGIN
  DECLARE @Gio INT=7;
  DECLARE @Tuyen INT;
  DECLARE @Xe INT;
  DECLARE @Gia INT;
  DECLARE @Dem INT=0;
  DECLARE chuyen CURSOR LOCAL FAST_FORWARD FOR
   SELECT t.MaTuyen, x.MaXe,
      CASE WHEN t.QuangDuongKm<50 THEN 90000
           WHEN t.QuangDuongKm<105 THEN 150000 ELSE 210000 END
   FROM dbo.TuyenDuong t
   CROSS APPLY (SELECT TOP 1 MaXe FROM dbo.XeKhach ORDER BY (t.MaTuyen+MaXe)%5,MaXe) x;
  OPEN chuyen;
  FETCH NEXT FROM chuyen INTO @Tuyen,@Xe,@Gia;
  WHILE @@FETCH_STATUS=0
  BEGIN
    DECLARE @KhoiHanh DATETIME2(0)=DATEADD(HOUR,@Gio,DATEADD(DAY,@Ngay,CAST(CAST(GETDATE() AS date) AS DATETIME2(0))));
    IF NOT EXISTS(SELECT 1 FROM dbo.ChuyenXe WHERE MaTuyen=@Tuyen AND MaXe=@Xe AND GioKhoiHanh=@KhoiHanh)
      INSERT dbo.ChuyenXe(MaTuyen,MaXe,GioKhoiHanh,GiaCoBan,TrangThai)
      VALUES(@Tuyen,@Xe,@KhoiHanh,@Gia,'MoBan');
    SET @Gio=7+(@Dem%4)*3;
    SET @Dem=@Dem+1;
    FETCH NEXT FROM chuyen INTO @Tuyen,@Xe,@Gia;
  END
  CLOSE chuyen;
  DEALLOCATE chuyen;
  SET @Ngay=@Ngay+1;
END
GO

-- Cập nhật giờ đến cho những chuyến mới thêm sau khi chạy seed.
UPDATE c SET GioDenDuKien=DATEADD(MINUTE,
    CASE WHEN t.QuangDuongKm<45 THEN 60
         ELSE CAST(CEILING(t.QuangDuongKm*60.0/45.0) AS INT) END, c.GioKhoiHanh)
FROM dbo.ChuyenXe c JOIN dbo.TuyenDuong t ON t.MaTuyen=c.MaTuyen
WHERE c.GioDenDuKien IS NULL;
GO

-- 7. Ve mau (da thanh toan, cho thanh toan). Chi chen neu chua co ma.
DECLARE @Khach INT=(SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoan WHERE Email='khach@dgvere.vn');
DECLARE @Chuyen INT=(SELECT TOP 1 MaChuyen FROM dbo.ChuyenXe WHERE GioKhoiHanh>SYSDATETIME() ORDER BY GioKhoiHanh);
DECLARE @Tram INT=(SELECT TOP 1 s.MaTram FROM dbo.TramDung s JOIN dbo.ChuyenXe c ON c.MaTuyen=s.MaTuyen WHERE c.MaChuyen=@Chuyen ORDER BY s.ThuTu);
IF @Khach IS NOT NULL AND @Chuyen IS NOT NULL AND @Tram IS NOT NULL
BEGIN
  IF NOT EXISTS(SELECT 1 FROM dbo.VeXe WHERE MaDatCho='DGV-MAU00001')
    INSERT dbo.VeXe(MaDatCho,MaChuyen,MaTaiKhoan,HoTenHanhKhach,SoDienThoai,MaGhe,MaTramDon,GhiChuDon,SoTien,TrangThaiThanhToan)
    VALUES('DGV-MAU00001',@Chuyen,@Khach,N'Khách hàng mẫu','0900000000','A01',@Tram,N'Vui lòng gọi trước','150000','DaThanhToan');
  IF NOT EXISTS(SELECT 1 FROM dbo.VeXe WHERE MaDatCho='DGV-MAU00002')
    INSERT dbo.VeXe(MaDatCho,MaChuyen,MaTaiKhoan,HoTenHanhKhach,SoDienThoai,MaGhe,MaTramDon,GhiChuDon,SoTien,TrangThaiThanhToan)
    VALUES('DGV-MAU00002',@Chuyen,@Khach,N'Khách hàng mẫu','0900000000','A02',@Tram,N'Đến sớm 15 phút','150000','ChoThanhToan');
END
GO

-- Bổ sung điểm trả và mã nhóm cho vé mẫu / vé cũ sau khi tạo trạm.
UPDATE v SET MaTramTra=tra.MaTram
FROM dbo.VeXe v
JOIN dbo.ChuyenXe c ON c.MaChuyen=v.MaChuyen
JOIN dbo.TramDung don ON don.MaTram=v.MaTramDon
OUTER APPLY (
  SELECT TOP 1 s.MaTram FROM dbo.TramDung s
  WHERE s.MaTuyen=c.MaTuyen AND s.LaDiemTra=1
    AND s.PhutSauXuatBen>don.PhutSauXuatBen
  ORDER BY s.PhutSauXuatBen,s.ThuTu
) tra
WHERE v.MaTramTra IS NULL AND tra.MaTram IS NOT NULL;
UPDATE dbo.VeXe SET MaNhomDatCho=MaDatCho WHERE MaNhomDatCho IS NULL;
GO

SELECT @@SERVERNAME AS TenSqlServer, DB_NAME() AS TenCoSoDuLieu;
SELECT 'NhaXe' AS Bang,COUNT(*) AS SoDong FROM dbo.NhaXe
UNION ALL SELECT 'TuyenDuong',COUNT(*) FROM dbo.TuyenDuong
UNION ALL SELECT 'TramDung',COUNT(*) FROM dbo.TramDung
UNION ALL SELECT 'XeKhach',COUNT(*) FROM dbo.XeKhach
UNION ALL SELECT 'ChuyenXe',COUNT(*) FROM dbo.ChuyenXe
UNION ALL SELECT 'TaiKhoan',COUNT(*) FROM dbo.TaiKhoan
UNION ALL SELECT 'VeXe',COUNT(*) FROM dbo.VeXe
UNION ALL SELECT 'BaoCaoKhan',COUNT(*) FROM dbo.BaoCaoKhan;
GO
