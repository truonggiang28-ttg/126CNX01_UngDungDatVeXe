<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:param name="TuKhoa" select="''"/>
  <xsl:param name="TrangThai" select="''"/>

  <xsl:variable name="chuHoa" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ'"/>
  <xsl:variable name="chuThuong" select="'abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ'"/>

  <xsl:template match="/DanhSachVeXe">
    <xsl:variable name="tuKhoaThuong" select="translate($TuKhoa, $chuHoa, $chuThuong)"/>
    <xsl:variable name="cacKetQua" select="VeXe[
      ($TuKhoa = ''
        or contains(translate(MaDatCho, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(HoTenHanhKhach, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(SoDienThoai, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(DiemDi, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(DiemDen, $chuHoa, $chuThuong), $tuKhoaThuong))
      and ($TrangThai = '' or TrangThaiThanhToan = $TrangThai)
    ]"/>
    <section class="bao-cao-xml">
      <p class="chu-mo">
        Nguồn dữ liệu: <strong>VeXe.xml</strong> · Xuất lúc <xsl:value-of select="@ngayXuat"/> ·
        Từ khóa: <strong><xsl:choose><xsl:when test="$TuKhoa != ''"><xsl:value-of select="$TuKhoa"/></xsl:when><xsl:otherwise>Tất cả</xsl:otherwise></xsl:choose></strong>
      </p>
      <div class="luoi-the luoi-3">
        <article class="the-thong-ke">
          <span>Tổng vé trong XML</span>
          <strong><xsl:value-of select="count(VeXe)"/></strong>
        </article>
        <article class="the-thong-ke">
          <span>Số vé khớp điều kiện</span>
          <strong><xsl:value-of select="count($cacKetQua)"/></strong>
        </article>
        <article class="the-thong-ke">
          <span>Tổng tiền các vé khớp</span>
          <strong><xsl:value-of select="format-number(sum($cacKetQua/SoTien), '#,##0')"/> đ</strong>
        </article>
      </div>
      <div class="the bang-trang">
        <h3>Danh sách vé xe (lọc &amp; cộng tổng bằng XSLT)</h3>
        <div class="bang-cuon">
          <table>
            <thead>
              <tr>
                <th>STT</th>
                <th>Mã đặt chỗ</th>
                <th>Hành khách</th>
                <th>Tuyến</th>
                <th>Ghế</th>
                <th>Số tiền</th>
                <th>Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              <xsl:choose>
                <xsl:when test="count($cacKetQua) = 0">
                  <tr>
                    <td colspan="7" style="text-align:center;color:#596b85;">Không có vé xe nào khớp điều kiện tìm kiếm.</td>
                  </tr>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:for-each select="$cacKetQua">
                    <xsl:sort select="MaVe" data-type="number" order="descending"/>
                    <tr>
                      <td><xsl:value-of select="position()"/></td>
                      <td><strong><xsl:value-of select="MaDatCho"/></strong></td>
                      <td><xsl:value-of select="HoTenHanhKhach"/> · <xsl:value-of select="SoDienThoai"/></td>
                      <td><xsl:value-of select="DiemDi"/> → <xsl:value-of select="DiemDen"/></td>
                      <td><xsl:value-of select="MaGhe"/></td>
                      <td><xsl:value-of select="format-number(SoTien, '#,##0')"/> đ</td>
                      <td>
                        <xsl:choose>
                          <xsl:when test="TrangThaiThanhToan='DaThanhToan'">Đã thanh toán</xsl:when>
                          <xsl:when test="TrangThaiThanhToan='DaHuy'">Đã hủy</xsl:when>
                          <xsl:otherwise>Chờ thanh toán</xsl:otherwise>
                        </xsl:choose>
                      </td>
                    </tr>
                  </xsl:for-each>
                </xsl:otherwise>
              </xsl:choose>
            </tbody>
          </table>
        </div>
      </div>
    </section>
  </xsl:template>
</xsl:stylesheet>
