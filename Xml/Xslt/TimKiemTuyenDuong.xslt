<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:param name="TuKhoa" select="''"/>
  <xsl:param name="TrangThai" select="''"/>

  <xsl:variable name="chuHoa" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ'"/>
  <xsl:variable name="chuThuong" select="'abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ'"/>

  <xsl:template match="/DanhSachTuyenDuong">
    <xsl:variable name="tuKhoaThuong" select="translate($TuKhoa, $chuHoa, $chuThuong)"/>
    <xsl:variable name="cacKetQua" select="TuyenDuong[
      $TuKhoa = ''
      or contains(translate(DiemDi, $chuHoa, $chuThuong), $tuKhoaThuong)
      or contains(translate(DiemDen, $chuHoa, $chuThuong), $tuKhoaThuong)
    ]"/>
    <section class="bao-cao-xml">
      <p class="chu-mo">
        Nguồn dữ liệu: <strong>TuyenDuong.xml</strong> · Xuất lúc <xsl:value-of select="@ngayXuat"/> ·
        Từ khóa: <strong><xsl:choose><xsl:when test="$TuKhoa != ''"><xsl:value-of select="$TuKhoa"/></xsl:when><xsl:otherwise>Tất cả</xsl:otherwise></xsl:choose></strong>
      </p>
      <div class="luoi-the luoi-3">
        <article class="the-thong-ke">
          <span>Tổng tuyến đường</span>
          <strong><xsl:value-of select="count(TuyenDuong)"/></strong>
        </article>
        <article class="the-thong-ke">
          <span>Số tuyến khớp</span>
          <strong><xsl:value-of select="count($cacKetQua)"/></strong>
        </article>
        <article class="the-thong-ke">
          <span>Tổng quãng đường (km)</span>
          <strong><xsl:value-of select="sum($cacKetQua/QuangDuongKm)"/> km</strong>
        </article>
      </div>
      <div class="the bang-trang">
        <h3>Danh sách tuyến đường (sắp xếp theo cự ly)</h3>
        <div class="bang-cuon">
          <table>
            <thead>
              <tr>
                <th>STT</th>
                <th>Mã tuyến</th>
                <th>Điểm đi</th>
                <th>Điểm đến</th>
                <th>Quãng đường (km)</th>
              </tr>
            </thead>
            <tbody>
              <xsl:choose>
                <xsl:when test="count($cacKetQua) = 0">
                  <tr>
                    <td colspan="5" style="text-align:center;color:#596b85;">Không có tuyến đường nào khớp từ khóa.</td>
                  </tr>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:for-each select="$cacKetQua">
                    <xsl:sort select="QuangDuongKm" data-type="number" order="ascending"/>
                    <tr>
                      <td><xsl:value-of select="position()"/></td>
                      <td>#<xsl:value-of select="MaTuyen"/></td>
                      <td><strong><xsl:value-of select="DiemDi"/></strong></td>
                      <td><strong><xsl:value-of select="DiemDen"/></strong></td>
                      <td><xsl:value-of select="QuangDuongKm"/> km</td>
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
