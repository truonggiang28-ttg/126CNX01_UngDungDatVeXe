# Quy ước đặt tên và phân lớp DGVeRe

## Tên dự án

- Project, solution, namespace, tên database: **DGVeRe**.
- Không dùng `DataMode`, `DemoTransportRepository` hoặc repository dữ liệu giả; `KhoDuLieuSql` là nguồn dữ liệu duy nhất.

## Folder controller

| Mục đích | File / controller mới |
|---|---|
| Trang chủ, tìm chuyến, chọn ghế, điểm đón, vé | `Controllers/KhachHang/KhachHangController.cs` |
| Quản trị nhà xe, tuyến, trạm, xe, chuyến, vé, báo cáo | `Controllers/QuanTri/QuanTriController.cs` |
| Login, đăng ký, đăng xuất | `Controllers/TaiKhoan/TaiKhoanController.cs` |
| Tìm kiếm live nguồn bên ngoài | `Controllers/KhamPha/KhamPhaController.cs` |

## Ví dụ quy đổi tên lớp/hàm

| Cách gọi tiếng Anh | Cách gọi tiếng Việt viết liền không dấu |
|---|---|
| `BusOperator` | `NhaXe` |
| `Route` | `TuyenDuong` |
| `Stop` | `TramDung` |
| `Vehicle` | `XeKhach` |
| `Trip` | `ChuyenXe` |
| `Booking/Ticket` | `VeXe` |
| `User` | `TaiKhoan` |
| `CalculatePrice` | `TinhGia` |
| `GetTrips` | `LayDanhSachChuyen` |
| `GetBookedSeats` | `LayGheDaDat` |
| `Reserve` | `TaoVe` |
| `GenerateTicketHtml` | `TaoVeHtml` |
| `GenerateReportHtml` | `TaoBaoCaoHtml` |

Các tên bắt buộc của framework như `Controller`, `ViewModel`, `SqlConnection`, `IActionResult`, `Program.cs`, `Views`, `wwwroot`, `appsettings.json` được giữ nguyên theo chuẩn ASP.NET Core để IDE/Tag Helper hoạt động.

## File XML được đặt lại tên

- `PricingRules.xml` → `QuyTacGiaVe.xml`
- `Seats.xml` → `SoDoGhe.xml`
- `StandardTicket.xslt` → `VeThuong.xslt`
- `PrintableTicket.xslt` → `VeIn.xslt`
- `AdminReport.xslt` → `BaoCaoQuanTri.xslt`
- `ReportData.xml` → `App_Data/BaoCao/BaoCaoDuLieu.xml` (được tạo động)

**Lưu ý:** Bản DGVeRe được dựng lại độc lập do không có toàn bộ ZIP gốc trong phiên thực thi này. Không áp dụng đổi tên trực tiếp trên các tệp chưa truy xuất được; cần so sánh nếu bạn có thay đổi mới trong project gốc.
