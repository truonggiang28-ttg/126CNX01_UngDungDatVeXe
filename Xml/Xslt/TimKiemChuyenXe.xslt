<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:param name="TuKhoa" select="''"/>
  <xsl:param name="TrangThai" select="''"/>

  <xsl:variable name="chuHoa" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ'"/>
  <xsl:variable name="chuThuong" select="'abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ'"/>

  <xsl:template match="/DanhSachChuyenXe">
    <xsl:variable name="tuKhoaThuong" select="translate($TuKhoa, $chuHoa, $chuThuong)"/>
    <xsl:variable name="cacKetQua" select="ChuyenXe[
      ($TuKhoa = ''
        or contains(translate(DiemDi, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(DiemDen, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(TenNhaXe, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(BienSo, $chuHoa, $chuThuong), $tuKhoaThuong))
      and ($TrangThai = '' or TrangThai = $TrangThai)
    ]"/>
    <section class="bao-cao-xml">
      <p class="chu-mo">
        Nguồn dữ liệu: <strong>ChuyenXe.xml</strong> · Xuất lúc <xsl:value-of select="@ngayXuat"/> ·
        Từ khóa: <strong><xsl:choose><xsl:when test="$TuKhoa != ''"><xsl:value-of select="$TuKhoa"/></xsl:when><xsl:otherwise>Tất cả</xsl:otherwise></xsl:choose></strong>
      </p>
      <div class="luoi-the luoi-3">
        <article class="the-thong-ke">
          <span>Tổng chuyến xe</span>
          <strong><xsl:value-of select="count(ChuyenXe)"/></strong>
        </article>
        <article class="the-thong-ke">
          <span>Chuyến khớp điều kiện</span>
          <strong><xsl:value-of select="count($cacKetQua)"/></strong>
        </article>
        <article class="the-thong-ke">
          <span>Đang mở bán</span>
          <strong><xsl:value-of select="count($cacKetQua[TrangThai='MoBan'])"/></strong>
        </article>
      </div>
      <div class="the bang-trang">
        <h3>Danh sách chuyến xe (lọc qua XSLT)</h3>
        <div class="bang-cuon">
          <table>
            <thead>
              <tr>
                <th>STT</th>
                <th>Mã</th>
                <th>Tuyến</th>
                <th>Nhà xe · Biển số</th>
                <th>Khởi hành</th>
                <th>Đến dự kiến</th>
                <th>Giá cơ bản</th>
                <th>Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              <xsl:choose>
                <xsl:when test="count($cacKetQua) = 0">
                  <tr>
                    <td colspan="8" style="text-align:center;color:#596b85;">Không có chuyến xe nào khớp điều kiện tìm kiếm.</td>
                  </tr>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:for-each select="$cacKetQua">
                    <xsl:sort select="GiaCoBan" data-type="number" order="ascending"/>
                    <tr>
                      <td><xsl:value-of select="position()"/></td>
                      <td>#<xsl:value-of select="MaChuyen"/></td>
                      <td><strong><xsl:value-of select="DiemDi"/> → <xsl:value-of select="DiemDen"/></strong></td>
                      <td><xsl:value-of select="TenNhaXe"/> · <xsl:value-of select="BienSo"/> (<xsl:value-of select="SoGhe"/> ghế)</td>
                      <td><xsl:value-of select="GioKhoiHanh"/></td>
                      <td><xsl:value-of select="GioDenDuKien"/></td>
                      <td><xsl:value-of select="format-number(GiaCoBan, '#,##0')"/> đ</td>
                      <td>
                        <xsl:choose>
                          <xsl:when test="TrangThai='MoBan'">Mở bán</xsl:when>
                          <xsl:otherwise>Tạm dừng</xsl:otherwise>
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
