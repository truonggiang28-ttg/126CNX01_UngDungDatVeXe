# DGVeRe · Phân tích bố cục giao diện

## 1. Vấn đề ở trang chọn điểm đón và điểm trả

Bản cũ dùng CSS chung cho nhãn biểu mẫu và kéo rộng cả ô radio. Mỗi điểm dừng bị chia thành nhiều hàng, nút tròn nằm giữa thẻ và liên kết bản đồ nằm dưới địa chỉ. Người dùng phải nhìn và cuộn nhiều hơn để so sánh các điểm dừng.

Bản mới trình bày mỗi điểm trên một hàng có ba cột cố định về thứ tự.

| Cột | Nội dung | Lý do bố trí |
| --- | --- | --- |
| Trái | Nút radio | Tất cả nút chọn thẳng hàng. Bấm tên, giờ hoặc địa chỉ cũng chọn được điểm. |
| Giữa | Giờ dự kiến, tên điểm và địa chỉ | Giờ và tên đậm giúp đọc nhanh. Địa chỉ dài tự xuống dòng trong cột này. |
| Phải | Biểu tượng và liên kết **Bản đồ** | Luôn ở cùng vị trí. Liên kết mở tab riêng để người dùng quay lại đơn đang đặt. |

Điểm đã chọn có nút tròn xanh, nền xanh nhạt và vạch xanh ở mép trái. Khi tìm kiếm, danh sách lọc theo tên và địa chỉ, hỗ trợ chữ tiếng Việt có dấu hoặc không dấu. Tóm tắt cập nhật ngay khi đổi lựa chọn. Nếu bộ lọc ẩn điểm đang chọn, trang hiển thị hướng dẫn và tạm khóa nút **Tiếp tục** cho đến khi người dùng xóa từ khóa hoặc chọn điểm khác. Ghi chú đón xe có thể thu gọn.

CSS của ô tìm kiếm, ô nhập liệu và nút radio được định nghĩa riêng. Hai trang sử dụng cùng bố cục hàng và cùng quy tắc lọc. Tên trường gửi về máy chủ là `maTramDon`, `maTramTra` và `ghiChuDon`.

## 2. Bố cục từng nhóm màn hình

| Khu vực | Sắp xếp theo thứ tự sử dụng |
| --- | --- |
| Trang chủ | Giới thiệu ngắn, minh họa xe và cung đường. Khối tìm chuyến nằm ngay dưới phần giới thiệu, tiếp theo là các chuyến sắp chạy. Trên điện thoại nhỏ, ưu tiên chỗ cho biểu mẫu. |
| Tìm chuyến | Điểm đi, điểm đến và ngày ở đầu trang. Mỗi kết quả chia phần hành trình và phần giá bằng đường nét đứt theo hình thức vé xe. Giờ khởi hành, giờ đến dự kiến và nút chọn ghế đều có vị trí nhất quán. |
| Đặt vé 5 bước | Tiêu đề ngắn, thanh tiến trình có dấu kiểm cho bước đã qua và màu navy cho bước đang làm. Bố cục máy tính dành cột trái rộng cho thao tác và cột phải cho tóm tắt. Trên điện thoại, tóm tắt chuyển xuống dưới. |
| Chọn ghế | Sơ đồ có lối đi, đầu xe và chú thích cho bốn trạng thái. Số ghế đã chọn và tạm tính cập nhật theo thao tác. |
| Hành khách và thanh toán | Biểu mẫu liên hệ ngắn. Trước khi xác nhận, người dùng đọc lại nhà xe, thời gian, điểm đón/trả, số ghế và giá. Hai cách thanh toán có nút radio riêng bên trái mỗi lựa chọn. |
| Vé của tôi và vé điện tử | Lịch sử chuyển sang thẻ vé có mã đặt chỗ, tuyến, giờ, ghế và trạng thái. Vé điện tử ưu tiên tuyến và mã đặt chỗ. Bản in XSLT dùng bố cục riêng phù hợp với in và lưu PDF. |
| Tài khoản và khám phá | Màn hình tài khoản chia phần minh họa và biểu mẫu. Khám phá đặt ô tìm kiếm và từ khóa gợi ý ở đầu, sau đó hiển thị kết quả theo thẻ. |
| Quản trị | Thanh điều hướng bên trái cho biết mục đang mở. Trang tổng quan đưa số liệu và lối tắt lên đầu. Trang quản lý đặt biểu mẫu song song với bảng trên màn hình rộng. Bảng nhiều cột cuộn trong khung của bảng khi cần. |
| Báo cáo và cảnh báo | Bảng tổng hợp trong báo cáo XML đi sau số liệu chính. Cảnh báo cần xử lý có viền hồng, cảnh báo đã hoàn tất có nhãn xanh. Hành khách xem được các điểm dừng khi gửi báo cáo. |

## 3. Màu và mật độ

Xanh navy `#102659` dùng cho nhận diện, tiêu đề, nút chính và bước hiện tại. Xanh trời `#DBF2FC` cùng các sắc xanh nhạt dùng cho nền và vùng chọn. Hồng san hô `#FD6E88` làm điểm nhấn ở vạch tiêu đề, số bước hiện tại và chi tiết minh họa. Tổng tiền có màu hồng đậm để đọc rõ trên nền trắng.

Thanh đầu trang được rút gọn, số bước chỉ hiện trong thanh tiến trình và số kết quả lọc nằm cạnh ô tìm kiếm trên máy tính. Khoảng cách trong danh sách điểm dừng và các biểu mẫu đủ để phân biệt nhóm thông tin, đồng thời đưa được nhiều dòng vào cùng một khung. Nhãn và màu hỗ trợ nhau khi phân biệt trạng thái.

## 4. Kiểm tra bản cập nhật

- Build bản Release với .NET 8 thành công, 0 lỗi và 0 cảnh báo.
- Mở các màn hình khách hàng và quản trị trên trình duyệt bằng dữ liệu mẫu. Kiểm tra khung hẹp 320 px và 390 px ở các màn hình đại diện.
- Thử chọn hai ghế và kiểm tra tạm tính, chọn điểm bằng tên, lọc không dấu, xử lý khi không có kết quả, ghi chú thu gọn và chuyển từ điểm đón sang điểm trả.
- Kiểm tra trang lịch sử, vé điện tử, vé in, báo cáo XML và cảnh báo bằng dữ liệu mẫu. Kiểm thử kết nối và lưu vé với SQL Server thực hiện trên máy đã cấu hình database DGVeRe.
