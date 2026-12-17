# DGVeRe — Đánh giá & Đối chiếu Công nghệ XML cho Báo cáo Môn học

## Tổng kết: 10 nhóm chức năng XML + 10 lược đồ XSD + 7 XSLT + Web Service / RSS 2.0

| STT | Nghiệp vụ / Công nghệ XML | Tệp XML / XSD / XSLT | Lớp & Phương thức C# | Nơi hoạt động | Trạng thái |
|---|---|---|---|---|---|
| 1 | Giá vé động (LINQ to XML) | `Xml/QuyTacGiaVe.xml` | `GiaVeXml.TinhGia`, `TinhGiaChiTiet` | Trang chủ, tìm chuyến, thanh toán, API | Đã tích hợp |
| 2 | Gợi ý ghế (XPath) | `Xml/SoDoGhe.xml` | `GoiYGheXml.LaySoDoVaGoiY` | Chọn ghế | Đã tích hợp |
| 3 | Vé điện tử đa định dạng (XSLT) | `Xml/Xslt/VeThuong.xslt`, `VeIn.xslt` | `GiaoDienXml.TaoVeHtml` | Xem vé, in vé | Đã tích hợp |
| 4 | Dashboard báo cáo (XML → XSLT) | `App_Data/BaoCao/BaoCaoDuLieu.xml`, `BaoCaoQuanTri.xslt` | `GiaoDienXml.TaoBaoCaoHtml` | Quản trị → Báo cáo XML | Đã tích hợp |
| 5 | Danh mục tỉnh/thành từ XML | `Xml/TinhThanh.xml` | `TinhThanhXml.LayDanhSachTinh` | Trang chủ, tìm chuyến, tuyến đường | Đã tích hợp |
| 6 | Đồng bộ CSDL SQL Server ↔ XML hai chiều | `App_Data/XmlDb/*.xml` (5 bảng) | `DongBoXmlSql.XuatBangRaXml`, `DongBoXmlVeSql`, `KhoDuLieuSql.DongBoNhaXeTuXml`, `DongBoTuyenTuXml` | Trung tâm XML → CSDL ↔ XML (DOM) | Mới bổ sung |
| 7 | Thêm / Sửa / Xóa trực tiếp bằng XML DOM | `App_Data/XmlDb/NhaXe.xml`, `TuyenDuong.xml`, `Xml/QuyTacGiaVe.xml` | `DongBoXmlSql.Them/Sua/Xoa...XmlDom`, `GiaVeXml.Them/Sua/XoaQuyTac` (`XmlDocument`) | Trung tâm XML → CSDL ↔ XML & Quy tắc giá | Mới bổ sung |
| 8 | Tìm kiếm XML có tham số & Hiển thị trình duyệt bằng XSLT | `TimKiemNhaXe.xslt`, `TimKiemTuyenDuong.xslt`, `TimKiemChuyenXe.xslt`, `TimKiemVeXe.xslt` | `GiaoDienXml.TimKiemXslt` (`XslCompiledTransform` + `XsltArgumentList`) | Trung tâm XML → Tìm kiếm XSLT | Mới bổ sung |
| 9 | Kiểm tra hợp lệ XML Schema (XSD) trực quan | `Xml/Schemas/*.xsd` (10 lược đồ) | `KiemTraXml.DocVaKiemTra`, `KiemTraChiTiet`, `KiemTraTepChiTiet` (`XmlReaderSettings`) | Tự động khi đọc/ghi + Công cụ Kiểm tra XSD | Mở rộng toàn diện |
| 10 | XML Web Service & RSS 2.0 Feed | `/rss/chuyen-xe.xml`, `/api/xml/*` | `XmlDichVuController`, `DongBoXmlSql.TaoRssChuyenXeXml` | Public endpoints & Trung tâm XML → Web Service & RSS | Mới bổ sung |

---

## Bảng đối chiếu tiêu chí báo cáo môn Công nghệ XML (ĐH SPKT Đà Nẵng — UTE)

| Yêu cầu đề bài môn Công nghệ XML | Minh chứng cụ thể trong project `DGVeRe` |
|---|---|
| **Cơ sở dữ liệu (SQL Server)** | `Database/TaoCSDL_DGVeRe.sql` (8 bảng: `NhaXe`, `TuyenDuong`, `TramDung`, `XeKhach`, `ChuyenXe`, `TaiKhoan`, `VeXe`, `BaoCaoKhan`) và `Services/KhoDuLieuSql.cs`. |
| **XSD (Lược đồ XML)** | 10 tệp XSD trong `Xml/Schemas/`: `QuyTacGiaVe.xsd`, `SoDoGhe.xsd`, `TinhThanh.xsd`, `NhaXeDuLieu.xsd`, `TuyenDuongDuLieu.xsd`, `XeKhachDuLieu.xsd`, `ChuyenXeDuLieu.xsd`, `VeXeDuLieu.xsd`, `ThongTinVe.xsd`, `BaoCao.xsd`. |
| **XML (Dữ liệu & Cấu hình)** | Tệp cấu hình `Xml/QuyTacGiaVe.xml`, `Xml/SoDoGhe.xml`, `Xml/TinhThanh.xml` và tệp dữ liệu xuất từ SQL trong `App_Data/XmlDb/` (`NhaXe.xml`, `TuyenDuong.xml`, `XeKhach.xml`, `ChuyenXe.xml`, `VeXe.xml`), `App_Data/BaoCao/BaoCaoDuLieu.xml`. |
| **XSLT (Biến đổi giao diện & tìm kiếm)** | 7 stylesheet trong `Xml/Xslt/`: `VeThuong.xslt`, `VeIn.xslt`, `BaoCaoQuanTri.xslt`, `TimKiemNhaXe.xslt`, `TimKiemTuyenDuong.xslt`, `TimKiemChuyenXe.xslt`, `TimKiemVeXe.xslt`. |
| **Chuyển đổi Database → XML** | `DongBoXmlSql.XuatBangRaXml` & `XuatTatCaRaXml` dùng `XmlDocument` xuất 5 bảng SQL Server thành tệp XML và kiểm tra XSD trước khi lưu. |
| **Thêm / Sửa / Xóa trên XML (XML DOM)** | `GiaVeXml` (`ThemQuyTac`, `SuaQuyTac`, `XoaQuyTac`) và `DongBoXmlSql` (`Them/Sua/XoaNhaXeXmlDom`, `Them/Sua/XoaTuyenXmlDom`) thao tác `XmlDocument` (`CreateElement`, `SelectSingleNode`, `AppendChild`, `ReplaceChild`, `RemoveChild`). |
| **Tìm kiếm & Hiển thị lên trình duyệt (XSLT)** | `GiaoDienXml.TimKiemXslt` truyền tham số `TuKhoa`, `TrangThai` qua `XsltArgumentList`; `TrungTamXmlController.TimKiemXslt` và `XemTrinhDuyetXslt` kết xuất HTML hoàn chỉnh trên trình duyệt. |
| **Cập nhật dữ liệu XML → Database** | `DongBoXmlSql.DongBoXmlVeSql` kết hợp `KhoDuLieuSql.DongBoNhaXeTuXml` và `DongBoTuyenTuXml` đồng bộ ngược dữ liệu đã sửa trong XML về SQL Server trong `SqlTransaction`. |
| **Kiểm tra hợp lệ (XSD Validation)** | `KiemTraXml.KiemTraChiTiet` dùng `XmlReaderSettings` (`ValidationType.Schema`, `DtdProcessing.Prohibit`) báo lỗi chi tiết theo dòng/cột; giao diện thử nghiệm tại `TrungTamXml/KiemTraXsd`. |
| **Ứng dụng Web Service hoặc RSS** | `XmlDichVuController`: RSS 2.0 (`/rss/chuyen-xe.xml`) và 5 XML Web Service (`/api/xml/chuyen-xe`, `/api/xml/tinh-gia`, `/api/xml/tra-cuu-ve`, `/api/xml/tinh-thanh`, `/api/xml/quy-tac-gia`). |

---

## Chi tiết các cơ chế XML trong hệ thống

### 1. Cơ chế giá vé & CRUD XML DOM (`QuyTacGiaVe.xml`)
Tính từ giá cơ bản trong SQL Server. C# kiểm tra XSD qua `KiemTraXml.DocVaKiemTra` và đọc các thẻ `<QuyTac>` (`NgayLe`, `DatSom`, `GioChot`). Quản trị viên có thể Thêm/Sửa/Xóa quy tắc trực tiếp tại **Quản trị → Quy tắc giá XML**, thao tác bằng `XmlDocument` (`AppendChild`, `ReplaceChild`, `RemoveChild`) và kiểm tra XSD trước khi ghi xuống đĩa.

### 2. Gợi ý ghế bằng XPath (`SoDoGhe.xml`)
Sơ đồ mẫu lưu `ma`, `viTri`, `phia`, `gheNam`. SQL Server lưu ghế đã bán trong `VeXe`. `GoiYGheXml` tạo bản XML trong bộ nhớ, đánh dấu `trangThai` từ SQL rồi lọc bằng `XPathSelectElement` / `XPathSelectElements` theo sở thích `ItSayXe`, `CuaSo`, `GheNam`.

### 3. Vé điện tử & Báo cáo XSLT (`VeThuong.xslt`, `VeIn.xslt`, `BaoCaoQuanTri.xslt`)
Dữ liệu vé (`<ThongTinVe>`) và báo cáo (`<BaoCao>`) sau khi sinh từ SQL đều được xác thực qua `ThongTinVe.xsd` và `BaoCao.xsd` trước khi đưa vào `XslCompiledTransform` với `XsltSettings.Default` (chặn script và đọc tệp ngoài).

### 4. Đồng bộ hai chiều SQL Server ↔ XML & Tìm kiếm XSLT có tham số
- **SQL → XML:** Xuất 5 bảng (`NhaXe`, `TuyenDuong`, `XeKhach`, `ChuyenXe`, `VeXe`) vào `App_Data/XmlDb/`.
- **XML DOM CRUD & XML → SQL:** Hỗ trợ thêm/sửa/xóa nút trên `NhaXe.xml` và `TuyenDuong.xml` bằng `XmlDocument`, sau đó nhấn đồng bộ để cập nhật giao dịch (`SqlTransaction`) vào SQL Server.
- **Tìm kiếm XSLT:** Truyền `TuKhoa` và `TrangThai` qua `XsltArgumentList`; dùng `translate()` để so khớp tiếng Việt không phân biệt hoa thường, `<xsl:sort>` để sắp xếp, và `count()`/`sum()` để thống kê.

### 5. Bảo mật XML & Giới hạn phạm vi
- Mọi thao tác đọc/validate XML đều thiết lập `DtdProcessing = DtdProcessing.Prohibit` và `XmlResolver = null` để phòng chống lỗ hổng XXE (XML External Entity).
- Endpoint công khai `/api/xml/tra-cuu-ve` che bớt chữ số ở giữa số điện thoại trước khi trả về XML.
- Chức năng **Báo cáo khẩn cấp** (`BaoCaoKhan`) chỉ dùng SQL Server để lưu và theo dõi thủ công, **không dùng XML để phát hiện lệch tuyến hoặc GPS**.
