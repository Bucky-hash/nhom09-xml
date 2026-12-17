<?xml version="1.0" encoding="utf-8"?>
<!--
  BaoCaoTonKho.xslt - Báo cáo tồn kho, nhóm theo loại hàng
  Nguồn: <DuLieu> gồm DanhSachHangHoa + DanhSachLoaiHang
  Tham số: tuKhoa (tìm theo mã/tên), maLoai (lọc loại), sapHet = '1' (chỉ hàng dưới mức tối thiểu)
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:include href="Common.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="yes"/>

  <xsl:param name="tuKhoa" select="''"/>
  <xsl:param name="maLoai" select="''"/>
  <xsl:param name="sapHet" select="''"/>

  <!-- Các mặt hàng thỏa điều kiện lọc -->
  <xsl:variable name="dsHang" select="/DuLieu/DanhSachHangHoa/HangHoa[
      ($tuKhoa = '' or contains(translate(TenHang, $HOA, $THUONG), $tuKhoa) or contains(translate(MaHang, $HOA, $THUONG), $tuKhoa))
      and ($maLoai = '' or MaLoai = $maLoai)
      and ($sapHet = '' or number(SoLuongTon) &lt;= number(MucTonToiThieu))]"/>

  <!-- Tính tổng (DonGia x SoLuongTon) bằng đệ quy vì XSLT 1.0 không nhân được trong sum() -->
  <xsl:template name="tongGiaTri">
    <xsl:param name="ds"/>
    <xsl:param name="tong" select="0"/>
    <xsl:choose>
      <xsl:when test="$ds">
        <xsl:call-template name="tongGiaTri">
          <xsl:with-param name="ds" select="$ds[position() &gt; 1]"/>
          <xsl:with-param name="tong" select="$tong + $ds[1]/DonGia * $ds[1]/SoLuongTon"/>
        </xsl:call-template>
      </xsl:when>
      <xsl:otherwise><xsl:value-of select="$tong"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template match="/">
    <xsl:text disable-output-escaping="yes">&lt;!DOCTYPE html&gt;</xsl:text>
    <html lang="vi">
      <head>
        <meta charset="utf-8"/>
        <title>Báo cáo tồn kho</title>
        <xsl:call-template name="css"/>
      </head>
      <body>
        <div class="trang">
          <xsl:call-template name="dauTrang"/>
          <h1>BÁO CÁO TỒN KHO</h1>
          <div class="mo-ta">
            <xsl:choose>
              <xsl:when test="$tuKhoa != '' or $maLoai != '' or $sapHet != ''">
                Điều kiện lọc:
                <xsl:if test="$tuKhoa != ''"> từ khóa "<xsl:value-of select="$tuKhoa"/>"; </xsl:if>
                <xsl:if test="$maLoai != ''"> loại "<xsl:value-of select="/DuLieu/DanhSachLoaiHang/LoaiHang[MaLoai = $maLoai]/TenLoai"/>"; </xsl:if>
                <xsl:if test="$sapHet != ''"> chỉ hàng sắp hết; </xsl:if>
              </xsl:when>
              <xsl:otherwise>Tất cả mặt hàng trong kho</xsl:otherwise>
            </xsl:choose>
            — <xsl:value-of select="count($dsHang)"/> mặt hàng
          </div>

          <table>
            <tr>
              <th>STT</th><th>Mã hàng</th><th>Tên hàng</th><th>ĐVT</th>
              <th>Đơn giá</th><th>Tồn</th><th>Tối thiểu</th><th>Giá trị tồn</th><th>Trạng thái</th>
            </tr>
            <!-- Nhóm theo loại hàng -->
            <xsl:for-each select="/DuLieu/DanhSachLoaiHang/LoaiHang">
              <xsl:sort select="MaLoai"/>
              <xsl:variable name="ma" select="MaLoai"/>
              <xsl:variable name="nhom" select="$dsHang[MaLoai = $ma]"/>
              <xsl:if test="$nhom">
                <tr>
                  <td colspan="9" style="background:#dbe5f1;font-weight:700;color:#1e3a5f">
                    <xsl:value-of select="concat(MaLoai, ' - ', TenLoai)"/>
                    (<xsl:value-of select="count($nhom)"/> mặt hàng)
                  </td>
                </tr>
                <xsl:for-each select="$nhom">
                  <xsl:sort select="MaHang"/>
                  <tr>
                    <xsl:if test="number(SoLuongTon) &lt;= number(MucTonToiThieu)">
                      <xsl:attribute name="class">canh-bao</xsl:attribute>
                    </xsl:if>
                    <td class="giua"><xsl:value-of select="position()"/></td>
                    <td><xsl:value-of select="MaHang"/></td>
                    <td><xsl:value-of select="TenHang"/></td>
                    <td class="giua"><xsl:value-of select="DonViTinh"/></td>
                    <td class="phai"><xsl:call-template name="tien"><xsl:with-param name="giaTri" select="DonGia"/></xsl:call-template></td>
                    <td class="phai"><b><xsl:value-of select="SoLuongTon"/></b></td>
                    <td class="phai"><xsl:value-of select="MucTonToiThieu"/></td>
                    <td class="phai"><xsl:call-template name="tien"><xsl:with-param name="giaTri" select="DonGia * SoLuongTon"/></xsl:call-template></td>
                    <td class="giua">
                      <xsl:choose>
                        <xsl:when test="number(SoLuongTon) = 0"><span class="nhan nhan-do">Hết hàng</span></xsl:when>
                        <xsl:when test="number(SoLuongTon) &lt;= number(MucTonToiThieu)"><span class="nhan nhan-do">Sắp hết</span></xsl:when>
                        <xsl:otherwise><span class="nhan nhan-xanh">Đủ hàng</span></xsl:otherwise>
                      </xsl:choose>
                    </td>
                  </tr>
                </xsl:for-each>
              </xsl:if>
            </xsl:for-each>

            <xsl:if test="not($dsHang)">
              <tr><td colspan="9" class="rong">Không có mặt hàng nào phù hợp.</td></tr>
            </xsl:if>

            <tr class="tong">
              <td colspan="5" class="phai">TỔNG CỘNG</td>
              <td class="phai"><xsl:value-of select="sum($dsHang/SoLuongTon)"/></td>
              <td></td>
              <td class="phai">
                <xsl:variable name="tong">
                  <xsl:call-template name="tongGiaTri"><xsl:with-param name="ds" select="$dsHang"/></xsl:call-template>
                </xsl:variable>
                <xsl:call-template name="tien"><xsl:with-param name="giaTri" select="number($tong)"/></xsl:call-template>
              </td>
              <td class="giua"><xsl:value-of select="count($dsHang[number(SoLuongTon) &lt;= number(MucTonToiThieu)])"/> sắp hết</td>
            </tr>
          </table>
          <xsl:call-template name="chanTrang">
            <xsl:with-param name="ben1" select="'Người lập báo cáo'"/>
            <xsl:with-param name="ben2" select="'Quản lý kho'"/>
          </xsl:call-template>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
