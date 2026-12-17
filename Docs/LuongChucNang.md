# DGVeRe – Luồng nghiệp vụ mới

```text
Chọn tỉnh/thành đi và đến (TinhThanh.xml)
  → Chọn ngày / tìm chuyến từ SQL Server
  → Chọn chuyến, xem nhà xe và biển số
  → Chọn NHIỀU ghế (XPath + trạng thái vé SQL; tổng tiền JS)
  → Chọn điểm đón (trạm được nhà xe cho phép)
  → Chọn điểm trả (trạm sau điểm đón)
  → Điền thông tin liên hệ
  → Đăng nhập nếu cần
  → Xác nhận thanh toán (đầy đủ xe, biển số, ghế, ngày chạy, giờ đến dự kiến,
                       điểm đón/trả, giá từng ghế và tổng tiền)
  → SQL transaction đặt nhiều ghế + sinh mã nhóm
  → Vé XML/XSLT / Lịch sử
  → Báo cáo khẩn khi nghi ngờ lệch tuyến (khách chủ động gửi)
  → SQL BaoCaoKhan → Admin badge (poll 20 giây) → Ghi chú / xử lý
```

**Các nút quay lại**: chọn chuyến khác từ chọn ghế; chọn lại ghế từ điểm đón; đổi điểm đón ở điểm trả; đổi điểm trả tại bước thông tin; sửa thông tin ở bước thanh toán. Có nút Hủy ở mỗi bước; phiên được xóa, không tạo vé.

**Số liệu**: SQL Server là dữ liệu giao dịch duy nhất. Tỉnh thành, luật giá, metadata ghế và giao diện vé/báo cáo mới xử lý XML/XSLT.

**Phát hiện lệch tuyến tự động**: chưa được triển khai; cần thiết bị GPS, định tuyến chuẩn, ngưỡng lệch, xử lý sai số và quy trình xác minh trước khi có thể cảnh báo tự động.
