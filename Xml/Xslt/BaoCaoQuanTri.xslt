<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:template match="/BaoCao">
    <section class="bao-cao-xml">
      <p class="chu-mo">Kỳ báo cáo · Tháng <xsl:value-of select="@thang"/> · Cập nhật <xsl:value-of select="@ngayTao"/></p>
      <div class="luoi-the luoi-3">
        <article class="the-thong-ke"><span>Loại báo cáo</span><strong><xsl:choose><xsl:when test="@loai='tuyen'">Tuyến đông khách</xsl:when><xsl:otherwise>Doanh thu</xsl:otherwise></xsl:choose></strong></article>
        <article class="the-thong-ke"><span>Tổng vé</span><strong><xsl:value-of select="TongVe"/></strong></article>
        <article class="the-thong-ke"><span>Tổng doanh thu đã trả</span><strong><xsl:value-of select="TongDoanhThu"/> đ</strong></article>
      </div>
      <div class="the bang-trang"><h3>Phân tích theo tuyến</h3>
        <div class="bang-cuon"><table><thead><tr><th>Tuyến</th><th>Vé</th><th>Doanh thu (đ)</th></tr></thead>
          <tbody><xsl:for-each select="DanhSachTuyen/Tuyen"><xsl:sort select="SoVe" data-type="number" order="descending"/><tr>
            <td><xsl:value-of select="TenTuyen"/></td><td><xsl:value-of select="SoVe"/></td><td><xsl:value-of select="DoanhThu"/></td>
          </tr></xsl:for-each></tbody>
        </table></div>
      </div>
    </section>
  </xsl:template>
</xsl:stylesheet>
