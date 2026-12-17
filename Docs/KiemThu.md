# Danh sách kiểm thử cần thực hiện trong Visual Studio + SQL Server

## Đã kiểm tra tự động bằng Python trong môi trường tạo file

- [x] XML `QuyTacGiaVe.xml` hợp lệ theo XSD.
- [x] XML `SoDoGhe.xml` hợp lệ theo XSD.
- [x] XSLT `VeThuong`, `VeIn` và `BaoCaoQuanTri` biên dịch được trong bộ biến đổi chuẩn XSLT 1.0 và tạo HTML với dữ liệu thử.
- [x] `appsettings.json` và `launchSettings.json` đúng cú pháp JSON.
- [x] Mỗi class model/view model có file riêng.
- [x] Không sử dụng `DataMode` hoặc nguồn dữ liệu Demo.

## Cần xác nhận trên máy Windows có Visual Studio và SSMS

- [ ] `dotnet restore`, `dotnet build` thành công.
- [ ] SQL script trong SSMS chạy hết không lỗi.
- [ ] Sai `Server` trong connection string -> ứng dụng báo lỗi khi khởi động.
- [ ] Đúng Server, Database DGVeRe đã tạo -> trang chủ hiện danh sách chuyến.
- [ ] Tìm ngày/điểm đi/đến, chọn chuyến và quay lại đúng bộ lọc.
- [ ] Ghế đã đặt hiển thị trạng thái và không chọn lại được.
- [ ] Gợi ý XPath "ít say xe", "cửa sổ", "ghế nằm" đúng.
- [ ] Chọn ghế -> chọn điểm đón -> thanh toán; quay lại/hủy được.
- [ ] Đăng nhập tại bước thanh toán trở lại đúng chuyến đang đặt.
- [ ] Tạo vé thành công và giữ chỗ trong SQL; không trùng ghế khi 2 người đặt cùng lúc.
- [ ] Vé thường và bản in có điểm đón/nhà xe/giá tiền.
- [ ] Lịch sử vé theo đúng tài khoản.
- [ ] Admin quản lý nhà xe, tuyến, trạm, xe, chuyến và trạng thái vé.
- [ ] Báo cáo tháng và tuyến đông khách tạo file XML/HTML động.
- [ ] Live search có kết quả khi hai nguồn bên ngoài sẵn sàng.

**Chưa chạy thử `dotnet build`/SSMS trong môi trường tạo file này**, không đánh dấu đạt khi chưa được kiểm chứng thực tế.

## Kiểm thử bổ sung cho phiên bản 5 bước

- [ ] Danh sách 34 tỉnh/thành từ `TinhThanh.xml` hiển thị ở cả trang chủ và trang tìm chuyến.
- [ ] Chọn 2+ ghế, tổng tiền tăng đúng và nút tiếp tục chỉ bật khi có ghế được chọn.
- [ ] Quay lại chọn ghế vẫn đánh dấu ghế đã chọn trong cùng phiên.
- [ ] Điểm đón/trả chỉ hiện trạm được nhà xe khai thác tuyến cho phép.
- [ ] Chọn điểm trả trước điểm đón phải bị từ chối.
- [ ] Trước thanh toán hiển thị biển số, giờ chạy/đến dự kiến, tất cả ghế, điểm đón/trả, tổng giá.
- [ ] Đặt hai ghế cùng lượt tạo hai vé cùng `MaNhomDatCho` và không có ghế trùng.
- [ ] Gửi báo cáo nghi lệch tuyến từ tài khoản chủ vé tạo bản ghi `BaoCaoKhan`.
- [ ] Menu Admin cập nhật số cảnh báo còn mở khi tải lại số liệu (mặc định 20 giây).
- [ ] Admin cập nhật trạng thái và ghi chú; khách khác không thể gửi báo cáo bằng vé không phải của mình.
- [ ] Chạy lại script SQL không tạo trùng tuyến, chuyến mẫu, trạm dừng.
