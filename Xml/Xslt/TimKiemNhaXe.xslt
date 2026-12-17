<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" omit-xml-declaration="yes" encoding="utf-8"/>
  <xsl:param name="TuKhoa" select="''"/>
  <xsl:param name="TrangThai" select="''"/>

  <xsl:variable name="chuHoa" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ'"/>
  <xsl:variable name="chuThuong" select="'abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ'"/>

  <xsl:template match="/DanhSachNhaXe">
    <xsl:variable name="tuKhoaThuong" select="translate($TuKhoa, $chuHoa, $chuThuong)"/>
    <xsl:variable name="cacKetQua" select="NhaXe[
      ($TuKhoa = ''
        or contains(translate(TenNhaXe, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(SoDienThoai, $chuHoa, $chuThuong), $tuKhoaThuong)
        or contains(translate(MoTa, $chuHoa, $chuThuong), $tuKhoaThuong))
      and ($TrangThai = '' or DangHopTac = $TrangThai)
    ]"/>
    <section class="bao-cao-xml">
      <p class="chu-mo">
        Nguồn dữ liệu: <strong>NhaXe.xml</strong> · Xuất lúc <xsl:value-of select="@ngayXuat"/> ·
        Từ khóa: <strong><xsl:choose><xsl:when test="$TuKhoa != ''"><xsl:value-of select="$TuKhoa"/></xsl:when><xsl:otherwise>Tất cả</xsl:otherwise></xsl:choose></strong>
      </p>
      <div class="luoi-the luoi-3">
        <article class="the-thong-ke">
          <span>Tổng nhà xe trong XML</span>
          <strong><xsl:value-of select="count(NhaXe)"/></strong>
        </article>
        <article class="the-thong-ke">
          <span>Kết quả phù hợp XSLT</span>
          <strong><xsl:value-of select="count($cacKetQua)"/></strong>
        </article>
        <article class="the-thong-ke">
          <span>Đang hợp tác</span>
          <strong><xsl:value-of select="count($cacKetQua[DangHopTac='true'])"/></strong>
        </article>
      </div>
      <div class="the bang-trang">
        <h3>Danh sách nhà xe (lọc bằng XSLT 1.0)</h3>
        <div class="bang-cuon">
          <table>
            <thead>
              <tr>
                <th>STT</th>
                <th>Mã</th>
                <th>Tên nhà xe</th>
                <th>Số điện thoại</th>
                <th>Mô tả</th>
                <th>Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              <xsl:choose>
                <xsl:when test="count($cacKetQua) = 0">
                  <tr>
                    <td colspan="6" style="text-align:center;color:#596b85;">Không có nhà xe nào khớp điều kiện tìm kiếm.</td>
                  </tr>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:for-each select="$cacKetQua">
                    <xsl:sort select="TenNhaXe" order="ascending"/>
                    <tr>
                      <td><xsl:value-of select="position()"/></td>
                      <td>#<xsl:value-of select="MaNhaXe"/></td>
                      <td><strong><xsl:value-of select="TenNhaXe"/></strong></td>
                      <td><xsl:value-of select="SoDienThoai"/></td>
                      <td><xsl:value-of select="MoTa"/></td>
                      <td>
                        <xsl:choose>
                          <xsl:when test="DangHopTac='true'">Đang hợp tác</xsl:when>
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
