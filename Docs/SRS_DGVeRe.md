# SRS & Hướng dẫn kiến trúc — DGVeRe

## 1. Tổng quan

DGVeRe là hệ thống web đặt vé xe khách liên tỉnh trực tuyến (ASP.NET Core MVC .NET 8 / SQL Server) có quy tắc giá XML, gợi ý ghế XPath, vé XSLT và báo cáo động XSLT. Mục tiêu phiên bản đồ án là cho phép đặt chỗ, quản lý dữ liệu vận hành và minh họa XML tham gia xử lý nghiệp vụ. Không tích hợp cổng thanh toán thật.

## 2. Tác nhân

- Khách chưa đăng nhập: tra cứu chuyến, xem sơ đồ ghế, xem nhà xe, tìm bài viết bên ngoài.
- Khách đăng nhập: chọn ghế, chọn điểm đón, đặt chỗ, xem lịch sử và vé điện tử.
- Quản trị: quản lý tuyến, trạm dừng, nhà xe hợp tác, xe, chuyến, vé và báo cáo.

## 3. Yêu cầu chức năng

| Mã | Yêu cầu | Điều kiện hoàn thành |
|---|---|---|
| KH01 | Chọn tỉnh/thành đi, tỉnh/thành đến, ngày đi | Hai danh sách từ `TinhThanh.xml`, tìm chuyến mở bán từ SQL Server |
| KH02 | Xem nhà xe khai thác | Tên nhà xe hiện trên thẻ chuyến và vé |
| KH03 | Chọn nhiều ghế, gợi ý XPath | 1–8 ghế/lượt, tổng tiền cập nhật tức thì; ghế đã đặt không được chọn |
| KH04 | Chọn điểm đón và điểm trả | Lọc theo tuyến/nhà xe, điểm trả phải sau điểm đón, quay lại/hủy được |
| KH05 | Nhập thông tin và xác nhận thanh toán | Review toàn bộ chi tiết chuyến, nhiều ghế trong một transaction; giá tính lại server |
| KH06 | Vé điện tử, vé in | XML → XSLT; hiện biển số, giờ đến dự kiến, ghế, điểm đón và điểm trả |
| KH07 | Lịch sử vé | Chỉ tài khoản sở hữu hoặc Admin xem được |
| KH08 | Khám phá nguồn bên ngoài | Live search Wikipedia / Google News và link gốc |
| QT01 | Quản lý nhà xe hợp tác | Tạo/sửa/tạm dừng |
| QT02 | Quản lý tuyến, trạm, xe, chuyến | Tạo/sửa qua form có xác thực |
| QT03 | Quản lý vé và trạng thái | Cập nhật trạng thái theo quyền Admin |
| QT04 | Báo cáo XML/XSLT | Theo tháng, card và bảng tuyến/đã thanh toán |
| AT01 | Báo cáo khẩn từ khách | Khách chủ động báo cáo nghi lệch tuyến từ vé của mình; lưu SQL và kiểm tra quyền |
| AT02 | Cảnh báo cho Admin | Badge làm mới 20 giây, danh sách báo cáo, trạng thái xử lý và ghi chú |
| HT01 | Đăng ký/đăng nhập | Cookie Authentication và mật khẩu PBKDF2 |
| XML01 | Giá vé động | Quy tắc đọc từ XML bằng LINQ to XML |
| XML02 | Gợi ý ghế | XPath lọc theo vị trí/cửa sổ/ghế nằm |
| XML03 | Vé nhiều kiểu | Một dữ liệu XML sinh hai kiểu HTML qua XSLT |
| XML04 | Dashboard | SQL → XML vật lý → XSLT thành HTML |
| XML05 | Cấu trúc XML | Kiểm tra XML bằng XSD, sai phải báo lỗi |
| XML06 | Danh mục tỉnh/thành XML | 34 tỉnh/thành cung cấp lựa chọn ở trang tìm chuyến |

## 4. Yêu cầu phi chức năng

- Dữ liệu nghiệp vụ nằm duy nhất trong SQL Server; ứng dụng kiểm tra kết nối khi khởi động, sai tên server thì không dùng dữ liệu giả.
- Đầu vào SQL qua parameter; mật khẩu được băm PBKDF2-SHA256, phân quyền khách / Admin bằng Cookie.
- Đặt ghế dùng giao dịch ở mức `Serializable` và khóa SQL tránh ghi đồng thời.
- CSS responsive ở desktop/tablet/mobile; bộ màu `#DBF2FC`, `#072059`, `#fd6e88`.
- File XML đầu vào được kiểm tra XSD; cấu hình XSLT không cho phép script/đọc file ngoài.
- Biểu mẫu POST dùng anti-forgery token, truy cập vé kiểm tra quyền chủ sở hữu.
- Tìm kiếm nguồn bên ngoài hiển thị liên kết nguồn gốc và xử lý lỗi mạng.

## 5. Kiến trúc và luồng dữ liệu

```text
Khách / Admin → Razor Views → Controller theo phân hệ
                           |
                           +→ KhoDuLieuSql → SQL Server DGVeRe
                           |                    |
                           |                    +→ tài khoản / vé / chuyến / xe / tuyến
                           |
                           +→ GiaVeXml → QuyTacGiaVe.xml + XSD
                           +→ GoiYGheXml → SoDoGhe.xml + XPath + ghế đã đặt SQL
                           +→ GiaoDienXml → XML trong bộ nhớ → VeThuong/VeIn.xslt
                           +→ GiaoDienXml → BaoCaoDuLieu.xml → BaoCaoQuanTri.xslt
                           +→ TimKiemBenNgoai → Wikipedia / Google News
```

## 6. Quy trình đặt vé mới

1. Khách chọn **tỉnh/thành đi và đến** từ `TinhThanh.xml`, sau đó chọn ngày.
2. Khách chọn chuyến, chọn **nhiều ghế**; JS cộng tổng giá ngay từ giá mỗi ghế đã tính bằng LINQ to XML.
3. Khách chọn **điểm đón** theo danh sách được nhà xe cho phép (có thể là bến xe/cây xăng).
4. Khách chọn **điểm trả**, chỉ trong những trạm có thứ tự thời gian sau điểm đón.
5. Khách nhập họ tên/điện thoại. Thông tin tạm lưu trong Session.
6. Khách xác nhận thanh toán, thấy **nhà xe, biển số, giờ chạy/giờ đến dự kiến, các ghế, điểm đón/trả và tổng giá**.
7. Server tính lại giá XML, kiểm tra ghế và trạm, tạo nhiều vé **trong một transaction SQL**; in vé bằng XSLT.
8. Từ vé, khách có thể **báo cáo khẩn khi nghi ngờ lệch tuyến**; Admin thấy số cảnh báo mới, mở nội dung và cập nhật trạng thái xử lý.

**Giới hạn:** Không có GPS và tự động xác minh sai lệch lộ trình; cảnh báo là báo cáo thủ công. Giá bán trên giao diện là tạm tính; thanh toán online mô phỏng, không thu tiền thật.

## 7. Các ngoại lệ quan trọng

- Không kết nối SQL Server: ứng dụng dừng khởi động và hiển thị lỗi.
- XML sai XSD: báo lỗi, không dùng cấu hình không hợp lệ.
- Hai người đặt cùng ghế: giao dịch của người đến sau phải bị từ chối.
- Ghế không tồn tại/sai trạm: từ chối lưu vé.
- Không có kết quả Internet: hiển thị trạng thái tìm kiếm, không tạo bài viết giả.
- Không có dữ liệu cho báo cáo tháng: hiển thị các tuyến với 0 vé/0 doanh thu.

## 8. Giới hạn và hướng mở rộng

Đây là bản đồ án minh họa. Chưa triển khai thanh toán thật, OTP, hệ thống phân quyền nhà xe riêng, quản lý bảo lưu/hủy vé theo chính sách hoàn tiền, QR ký số, xuất PDF trực tiếp trên server, dashboard biểu đồ và nhật ký audit chi tiết cho luật giá.

## 9. Tiêu chí nghiệm thu

- Mở được `DGVeRe.sln`, chạy script SQL trên cùng SQL Server trong `appsettings.json`.
- Đăng nhập 2 tài khoản mẫu được, thao tác đặt vé tạo bản ghi trong `dbo.VeXe`.
- Thay giá trong XML thì kết quả tiền vé thay đổi mà không sửa C#.
- Đổi sở thích gợi ý ghế làm thay đổi các ghế được tô nổi qua XPath.
- Hai XSLT vé và XSLT báo cáo tạo HTML có dữ liệu thực.
- Khi sửa sai `Server`, hệ thống không tự vào web qua dữ liệu Demo.
