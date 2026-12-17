<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:template match="/ThongTinVe">
    <section class="ve-dien-tu">
      <header class="ve-dau"><div class="ve-thuong-hieu">DGVeRe <small>VÉ ĐIỆN TỬ</small></div><div class="ma-ve">Mã đặt chỗ <strong><xsl:value-of select="MaDatCho"/></strong></div></header>
      <h2><xsl:value-of select="DiemDi"/> <span>→</span> <xsl:value-of select="DiemDen"/></h2>
      <p class="chu-mo"><xsl:value-of select="NhaXe"/> · <xsl:value-of select="BienSo"/></p>
      <div class="ve-luoi">
        <div><span>Hành khách</span><strong><xsl:value-of select="HoTen"/></strong></div>
        <div><span>Số điện thoại</span><strong><xsl:value-of select="SoDienThoai"/></strong></div>
        <div><span>Giờ chạy</span><strong><xsl:value-of select="GioKhoiHanh"/></strong></div>
        <div><span>Giờ đến dự kiến</span><strong><xsl:value-of select="GioDenDuKien"/></strong></div>
        <div><span>Ghế</span><strong><xsl:value-of select="Ghe"/></strong></div>
        <div><span>Điểm đón</span><strong><xsl:value-of select="DiemDon"/></strong><small><xsl:value-of select="DiaChiDon"/></small></div>
        <div><span>Điểm trả</span><strong><xsl:value-of select="DiemTra"/></strong><small><xsl:value-of select="DiaChiTra"/></small></div>
        <div><span>Thành tiền</span><strong><xsl:value-of select="SoTien"/> đ</strong></div>
        <div><span>Trạng thái</span><strong><xsl:choose><xsl:when test="TrangThai='DaThanhToan'">Đã thanh toán</xsl:when><xsl:when test="TrangThai='DaHuy'">Đã hủy</xsl:when><xsl:otherwise>Chờ thanh toán</xsl:otherwise></xsl:choose></strong></div>
      </div>
      <p><strong>Ghi chú:</strong> <xsl:value-of select="GhiChu"/></p>
      <p class="chu-mo">Vui lòng có mặt trước giờ khởi hành 15 phút và xuất trình mã đặt chỗ. Thanh toán trực tuyến trong dự án là mô phỏng.</p>
    </section>
  </xsl:template>
</xsl:stylesheet>
