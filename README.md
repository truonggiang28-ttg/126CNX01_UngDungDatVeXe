# DGVeRe — Hệ thống đặt vé xe khách với SQL Server và XML

## Bản giao diện mới

Giải nén và mở `DGVeRe.sln` bằng Visual Studio 2022. Nếu máy đã chạy bản đặt vé 5 bước, dùng lại chuỗi kết nối SQL Server của bạn trong `appsettings.json`. Chạy script tạo database ở mục bên dưới nếu đây là lần đầu cài project hoặc database đang ở bản trước luồng 5 bước.

Xem [Phân tích bố cục giao diện](Docs/PhanTichBoCucGiaoDien.md) để biết cách bố trí từng nhóm màn hình và phạm vi kiểm tra.

## Mở project lần đầu

**Yêu cầu:** Windows, Visual Studio 2022 17.8+ (workload ASP.NET and web development), .NET 8 SDK, SQL Server/SQL Server Express, SSMS, kết nối Internet nếu dùng mục Khám phá.

1. Mở SSMS và kết nối đúng SQL Server instance.
2. Mở `Database/TaoCSDL_DGVeRe.sql` bằng SSMS, chọn Execute (F5). Script tạo database **DGVeRe**, 8 bảng (gồm cảnh báo khẩn) và dữ liệu mẫu. Có thể chạy lại; không dùng `DROP`.
3. Mở `appsettings.json`, đổi `Server=.;` thành tên SQL Server trong SSMS, ví dụ `Server=DESKTOP-ABC\\SQLEXPRESS;` nếu đang dùng SQL Express.
4. Mở `DGVeRe.sln` bằng Visual Studio, đợi NuGet khôi phục `Microsoft.Data.SqlClient`, chọn cấu hình `DGVeRe` và F5.
5. Ứng dụng **chỉ dùng SQL Server**, không có chế độ Demo hoặc fallback. Sai server/thiếu database -> ứng dụng báo lỗi ngay khi khởi động.

**Tài khoản minh họa:**
- Quản trị: `admin@dgvere.vn` / `Admin@123`
- Khách hàng: `khach@dgvere.vn` / `Khach@123`

Đổi mật khẩu mẫu trước khi triển khai công khai. Toàn bộ nhà xe và số liên hệ trong script chỉ là dữ liệu minh họa. **Thanh toán online là mô phỏng**, không kết nối cổng thanh toán thật.

## Cấu trúc rõ ràng

```text
DGVeRe.sln
  Controllers/
    KhachHang/KhachHangController.cs   # Tìm chuyến, chọn ghế, điểm đón, đặt vé, xem vé
    QuanTri/QuanTriController.cs       # Nhà xe, tuyến, trạm, xe, chuyến, vé, báo cáo
    TaiKhoan/TaiKhoanController.cs     # Đăng nhập, đăng ký, đăng xuất
    KhamPha/KhamPhaController.cs       # Tìm bài viết và thông tin ngoài
  Models/                             # Mỗi model và view-model 1 file, tiếng Việt không dấu
  Services/
    KhoDuLieuSql.cs                    # ADO.NET / SQL Server, truy vấn tham số, giao dịch
    GiaVeXml.cs                       # LINQ to XML, tính giá động
    GoiYGheXml.cs                     # XPath, gợi ý theo sở thích
    GiaoDienXml.cs                     # XSLT vé và dashboard
    KiemTraXml.cs                      # XSD
  Xml/
    QuyTacGiaVe.xml / SoDoGhe.xml / TinhThanh.xml
    Schemas/QuyTacGiaVe.xsd / SoDoGhe.xsd / TinhThanh.xsd
    Xslt/VeThuong.xslt / VeIn.xslt / BaoCaoQuanTri.xslt
  App_Data/BaoCao/BaoCaoDuLieu.xml    # Được sinh mỗi khi xem báo cáo
  Database/TaoCSDL_DGVeRe.sql
  Views/KhachHang,QuanTri,TaiKhoan,KhamPha,Shared
  wwwroot/css/giaodien.css
```

## Luồng dữ liệu

SQL Server (lưu tài khoản/tuyến/xe/chuyến/vé) → C# `KhoDuLieuSql` → MVC Views.

Ở nghiệp vụ XML:
- Giá vé: SQL `GiaCoBan` → LINQ to XML đọc `QuyTacGiaVe.xml` → giá sau điều chỉnh. Chỉnh file XML sẽ ảnh hưởng phép tính khi tải lại trang.
- Ghế: SQL lấy ghế đã đặt + `SoDoGhe.xml` cung cấp vị trí/thuộc tính → XPath lọc ghế gợi ý → HTML sơ đồ.
- Vé: SQL vé → C# tạo XML trong bộ nhớ → XSLT (`VeThuong`/`VeIn`) → HTML/PDF thông qua chức năng in của trình duyệt.
- Báo cáo: SQL tổng hợp → C# tạo và lưu `BaoCaoDuLieu.xml` → XSLT `BaoCaoQuanTri.xslt` → Dashboard HTML.
- XSD kiểm tra hợp lệ dữ liệu cấu hình đầu vào, nếu XML sai cấu trúc sẽ báo lỗi thay vì sử dụng dữ liệu không chắc chắn.

## Lưu ý chất lượng và giới hạn

- Đã triển khai mẫu 4 nghiệp vụ XML, trong đó 2 là xử lý nghiệp vụ, 2 là xuất giao diện. Chi tiết đánh giá tại `Docs/DanhGiaChucNangXml.md`.
- Sơ đồ ghế hiện hỗ trợ 8, 12, 16 chỗ; muốn thêm số ghế khác cần thêm template trong XML.
- Không có cổng thanh toán thật; không có OTP/đổi mật khẩu; không có đồng bộ lịch xe nhà xe ngoài.
- Live search từ Wikipedia và Google News là tra cứu nguồn ngoài, phụ thuộc mạng và chính sách endpoint của bên thứ ba.
- SQL là nguồn dữ liệu duy nhất; XML lưu quy tắc/metadata và dữ liệu biến đổi chứ không thay thế SQL.

---

## CẬP NHẬT: luồng đặt vé 5 bước và cảnh báo khẩn cấp

Nếu nâng cấp từ bản trước khi có luồng 5 bước, chạy `Database/TaoCSDL_DGVeRe.sql` trong SSMS rồi khởi động lại ứng dụng. Script bổ sung `BaoCaoKhan`, các cột mới cho điểm trả, giờ đến dự kiến và mã nhóm vé. Không có lệnh DROP bảng. Nên sao lưu database trước khi cập nhật.

### Luồng khách hàng

1. **Tìm chuyến:** Điểm đi/đến là 2 ô **select** đọc từ `Xml/TinhThanh.xml` (34 tỉnh, thành cấp tỉnh); chọn ngày và tìm chuyến trong SQL Server. Tỉnh chưa có tuyến thì hiển thị danh sách trống, không bịa chuyến. Trong SQL ví dụ có các tuyến Đà Nẵng, Huế, Quảng Trị, Quảng Ngãi, Hà Tĩnh.
2. **Chọn nhiều ghế:** checkbox, tối đa 8 ghế/đơn; số lượng và tổng giá cập nhật tức thời bằng JavaScript. Giá mỗi ghế tính từ `QuyTacGiaVe.xml`. Ghế chưa giữ cho đến khi đặt chỗ thành công. Có nút đổi chuyến, hủy.
3. **Chọn điểm đón:** danh sách bến xe/cây xăng từ `TramDung`, chỉ những trạm được nhà xe vận hành cho phép. Hiển thị giờ dự kiến và địa chỉ; có tìm kiếm nhanh trong danh sách.
4. **Chọn điểm trả:** chỉ trạm được phép với thời gian dự kiến **sau điểm đón**.
5. **Thông tin hành khách:** tên và số điện thoại người đại diện đặt vé. Bước cuối **Thanh toán** hiển thị đầy đủ nhà xe, biển số, tuyến, giờ chạy/đến dự kiến, ghế, điểm đón, điểm trả, giá mỗi ghế, tổng tiền, hình thức thanh toán. Chỉ hỗ trợ giữ chỗ tại quầy và mô phỏng thanh toán, **không thu tiền thật**.

Trạng thái quy trình lưu trong **ASP.NET Core Session (25 phút)**, không tin giá/tên ghế gửi từ trình duyệt. Trước khi tạo vé, server truy vấn lại SQL, kiểm tra trạng thái ghế và điểm dừng. Mọi ghế trong cùng một lượt được INSERT trong **một transaction Serializable**; nếu một ghế không hợp lệ, cả lượt đặt thất bại. Các vé cùng lượt chia sẻ `MaNhomDatCho`, mỗi ghế có một `MaDatCho` riêng.

### Báo cáo khẩn cấp khi nghi ngờ lệch tuyến

- Trong **Vé của tôi → Xem vé**, hành khách chọn **Báo cáo khẩn cấp / lệch tuyến**.
- Trang báo cáo hiển thị các điểm dừng theo lộ trình được cấu hình, cho phép nhập vị trí tự khai báo và mô tả.
- Báo cáo được lưu trong bảng `BaoCaoKhan`; Admin thấy **Cảnh báo khẩn** trong menu, số thông báo được lấy lại mỗi **20 giây** qua API `DemCanhBao`.
- Admin mở danh sách để xem thông tin chuyến/xe/người báo, cập nhật **Mới → Đang xử lý → Đã xử lý** và ghi chú hướng xử lý.

**Giới hạn an toàn:** Đây là chức năng **báo cáo thủ công, chưa có GPS, chưa tự xác minh xe đi lệch tuyến và không gửi SMS/push độc lập**. Nếu có nguy hiểm tức thời, người dùng cần liên hệ nhân viên nhà xe hoặc cơ quan hỗ trợ khẩn cấp phù hợp, không chỉ dựa vào web. Các trạm/địa chỉ/vị trí lộ trình trong SQL seed là thông tin minh họa.

### Admin quản lý điểm dừng

Admin → **Trạm dừng**: chọn tuyến, chọn nhà xe được phép sử dụng trạm (hoặc tất cả), bật **điểm đón** và/hoặc **điểm trả**, nhập số phút dự kiến kể từ xuất bến. Trạm đón/trả lọc theo tuyến và nhà xe vận hành chuyến. Cập nhật lại giờ đến dự kiến khi tạo/sửa chuyến xe.

### Kiểm thử nhanh

- Tìm `Huế → Đà Nẵng` và ngày phù hợp với dữ liệu SQL.
- Chọn 2–3 ghế, kiểm tra tổng tiền, quay lại chọn ghế giữ trạng thái, chọn điểm đón/trả và xác nhận ở màn hình thanh toán.
- Đăng nhập tài khoản `khach@dgvere.vn`, hoàn tất đặt chỗ, xem lịch sử 2 vé riêng cùng mã nhóm.
- Gửi báo cáo từ một vé, đăng nhập Admin, kiểm tra badge thông báo và thay đổi trạng thái.
- Chọn sai điểm trả, đặt ghế đã có người giữ, gửi dữ liệu không hợp lệ: phải từ chối.

**Kiểm tra bản giao diện:** `dotnet build -c Release` thành công với 0 lỗi và 0 cảnh báo. Các trang Razor và bản in XSLT đã được mở trên trình duyệt với dữ liệu mẫu. Dùng SQL Server đã thiết lập theo hướng dẫn trên để kiểm tra đăng nhập, lưu vé và báo cáo với dữ liệu của bạn.

---

## CẬP NHẬT: Trung tâm Công nghệ XML (đầy đủ tiêu chí đồ án môn XML)

Đăng nhập tài khoản Quản trị (`admin@dgvere.vn` / `Admin@123`) để truy cập nhóm menu **CÔNG NGHỆ XML** trong thanh bên:

1. **CSDL ↔ XML (DOM)** (`/TrungTamXml/DuLieuXml`):
   - Xuất 5 bảng SQL Server (`NhaXe`, `TuyenDuong`, `XeKhach`, `ChuyenXe`, `VeXe`) ra `App_Data/XmlDb/*.xml` bằng `XmlDocument` và kiểm tra khớp `Xml/Schemas/*DuLieu.xsd`.
   - Thêm, sửa, xóa trực tiếp các nút trong `NhaXe.xml` và `TuyenDuong.xml` bằng XML DOM (`AppendChild`, `ReplaceChild`, `RemoveChild`).
   - Đồng bộ ngược dữ liệu từ `NhaXe.xml` / `TuyenDuong.xml` về SQL Server trong `SqlTransaction`.
2. **Quy tắc giá XML** (`/TrungTamXml/QuyTacGiaVe`):
   - Thêm, sửa, xóa trực tiếp các phần tử `<QuyTac>` trong `Xml/QuyTacGiaVe.xml` bằng `XmlDocument`, tự động kiểm tra `QuyTacGiaVe.xsd`.
3. **Tìm kiếm XSLT** (`/TrungTamXml/TimKiemXslt`):
   - Truyền tham số `TuKhoa` và `TrangThai` qua `XsltArgumentList` cho 4 stylesheet (`TimKiemNhaXe.xslt`, `TimKiemTuyenDuong.xslt`, `TimKiemChuyenXe.xslt`, `TimKiemVeXe.xslt`) và mở trang kết xuất độc lập trên trình duyệt.
4. **Kiểm tra XSD** (`/TrungTamXml/KiemTraXsd`):
   - Kiểm tra sức khỏe toàn bộ tệp XML hệ thống và thử nghiệm validator theo 10 lược đồ `.xsd` (báo lỗi chính xác theo dòng/cột).
5. **Web Service & RSS 2.0** (`/TrungTamXml/DichVuRss`):
   - Thử nghiệm trực tiếp RSS 2.0 (`/rss/chuyen-xe.xml`) và 5 XML Web Service (`/api/xml/chuyen-xe`, `/api/xml/tinh-gia`, `/api/xml/tra-cuu-ve`, `/api/xml/tinh-thanh`, `/api/xml/quy-tac-gia`).

Chi tiết bảng đối chiếu tiêu chí báo cáo xem tại `Docs/DanhGiaChucNangXml.md`.
