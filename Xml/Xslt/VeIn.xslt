<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:template match="/ThongTinVe">
    <div style="font-family:Arial,sans-serif;color:#102659;max-width:720px;margin:24px auto;padding:28px;border:1px solid #bdd1e4;border-top:7px solid #102659;border-radius:14px;line-height:1.5;">
      <h1 style="margin:0;font-size:28px;letter-spacing:-1px;">DGVeRe</h1><p style="margin:0 0 20px;color:#b53559;font-size:11px;letter-spacing:2px;">VÉ ĐIỆN TỬ · THÔNG TIN HÀNH TRÌNH</p>
      <h2 style="padding:16px;background:#e6f4fc;border-radius:9px;font-size:23px;"><xsl:value-of select="DiemDi"/> → <xsl:value-of select="DiemDen"/></h2>
      <table cellpadding="9" style="width:100%;border-collapse:collapse;font-size:13px;text-align:left;">
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Mã đặt chỗ</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="MaDatCho"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Nhà xe</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="NhaXe"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Biển số</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="BienSo"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Khởi hành</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="GioKhoiHanh"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Đến dự kiến</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="GioDenDuKien"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Hành khách</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="HoTen"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Điện thoại</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="SoDienThoai"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Ghế</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="Ghe"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Điểm đón</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="DiemDon"/> · <xsl:value-of select="DiaChiDon"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Điểm trả</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="DiemTra"/> · <xsl:value-of select="DiaChiTra"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Ghi chú</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="GhiChu"/></th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Giá vé</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:value-of select="SoTien"/> đ</th></tr>
        <tr><td style="color:#596b85;border-bottom:1px solid #e5edf4;width:140px;">Trạng thái</td><th style="border-bottom:1px solid #e5edf4;font-weight:600;"><xsl:choose><xsl:when test="TrangThai='DaThanhToan'">Đã thanh toán</xsl:when><xsl:when test="TrangThai='DaHuy'">Đã hủy</xsl:when><xsl:otherwise>Chờ thanh toán</xsl:otherwise></xsl:choose></th></tr>
      </table>
      <p style="text-align:center;">Vui lòng có mặt trước giờ khởi hành 15 phút.</p>
      <p style="font-size:12px;">Giữ mã đặt chỗ để xuất trình khi lên xe. Có thể lưu PDF bằng chức năng in của trình duyệt (Ctrl+P).</p>
    </div>
  </xsl:template>
</xsl:stylesheet>
