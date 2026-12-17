<?xml version="1.0" encoding="utf-8"?>
<!--
  ThongKeNhapXuat.xslt - Thống kê số lượng / giá trị nhập, xuất của từng mặt hàng trong một kỳ
  Tham số: tuNgay, denNgay dạng số yyyyMMdd (VD 20261001), moTaKy (chuỗi hiển thị)
  Dùng xsl:key để "join" chi tiết phiếu với phiếu (lấy ngày)
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:include href="Common.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="yes"/>

  <xsl:param name="tuNgay" select="'0'"/>
  <xsl:param name="denNgay" select="'99999999'"/>
  <xsl:param name="moTaKy" select="''"/>

  <xsl:key name="phieuNhap" match="PhieuNhap" use="MaPN"/>
  <xsl:key name="phieuXuat" match="PhieuXuat" use="MaPX"/>

  <!-- Chi tiết thuộc các phiếu nằm trong kỳ thống kê -->
  <xsl:variable name="ctNhap" select="/DuLieu/DanhSachChiTietPhieuNhap/ChiTietPhieuNhap[
      key('phieuNhap', MaPN)[number(translate(NgayNhap, '-', '')) &gt;= number($tuNgay)
                             and number(translate(NgayNhap, '-', '')) &lt;= number($denNgay)]]"/>
  <xsl:variable name="ctXuat" select="/DuLieu/DanhSachChiTietPhieuXuat/ChiTietPhieuXuat[
      key('phieuXuat', MaPX)[number(translate(NgayXuat, '-', '')) &gt;= number($tuNgay)
                             and number(translate(NgayXuat, '-', '')) &lt;= number($denNgay)]]"/>

  <!-- Tổng SoLuong x [đơn giá] (đơn giá là DonGiaNhap hoặc DonGiaXuat) -->
  <xsl:template name="tongTien">
    <xsl:param name="ds"/>
    <xsl:param name="tong" select="0"/>
    <xsl:choose>
      <xsl:when test="$ds">
        <xsl:call-template name="tongTien">
          <xsl:with-param name="ds" select="$ds[position() &gt; 1]"/>
          <xsl:with-param name="tong" select="$tong + $ds[1]/SoLuong * $ds[1]/*[starts-with(name(), 'DonGia')]"/>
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
        <title>Thống kê nhập xuất</title>
        <xsl:call-template name="css"/>
      </head>
      <body>
        <div class="trang">
          <xsl:call-template name="dauTrang"/>
          <h1>THỐNG KÊ NHẬP - XUẤT - TỒN</h1>
          <div class="mo-ta">
            <xsl:value-of select="$moTaKy"/> —
            <xsl:value-of select="count(/DuLieu/DanhSachPhieuNhap/PhieuNhap[number(translate(NgayNhap,'-','')) &gt;= number($tuNgay) and number(translate(NgayNhap,'-','')) &lt;= number($denNgay)])"/> phiếu nhập,
            <xsl:value-of select="count(/DuLieu/DanhSachPhieuXuat/PhieuXuat[number(translate(NgayXuat,'-','')) &gt;= number($tuNgay) and number(translate(NgayXuat,'-','')) &lt;= number($denNgay)])"/> phiếu xuất
          </div>
          <table>
            <tr>
              <th rowspan="2">STT</th><th rowspan="2">Mã hàng</th><th rowspan="2">Tên hàng</th><th rowspan="2">ĐVT</th>
              <th colspan="2">Nhập trong kỳ</th><th colspan="2">Xuất trong kỳ</th><th rowspan="2">Tồn hiện tại</th>
            </tr>
            <tr><th>Số lượng</th><th>Giá trị</th><th>Số lượng</th><th>Giá trị</th></tr>
            <xsl:for-each select="/DuLieu/DanhSachHangHoa/HangHoa">
              <xsl:sort select="MaHang"/>
              <xsl:variable name="ma" select="MaHang"/>
              <xsl:variable name="n" select="$ctNhap[MaHang = $ma]"/>
              <xsl:variable name="x" select="$ctXuat[MaHang = $ma]"/>
              <tr>
                <td class="giua"><xsl:value-of select="position()"/></td>
                <td><xsl:value-of select="MaHang"/></td>
                <td><xsl:value-of select="TenHang"/></td>
                <td class="giua"><xsl:value-of select="DonViTinh"/></td>
                <td class="phai"><xsl:value-of select="sum($n/SoLuong)"/></td>
                <td class="phai">
                  <xsl:variable name="gt"><xsl:call-template name="tongTien"><xsl:with-param name="ds" select="$n"/></xsl:call-template></xsl:variable>
                  <xsl:call-template name="tien"><xsl:with-param name="giaTri" select="number($gt)"/></xsl:call-template>
                </td>
                <td class="phai"><xsl:value-of select="sum($x/SoLuong)"/></td>
                <td class="phai">
                  <xsl:variable name="gt"><xsl:call-template name="tongTien"><xsl:with-param name="ds" select="$x"/></xsl:call-template></xsl:variable>
                  <xsl:call-template name="tien"><xsl:with-param name="giaTri" select="number($gt)"/></xsl:call-template>
                </td>
                <td class="phai"><b><xsl:value-of select="SoLuongTon"/></b></td>
              </tr>
            </xsl:for-each>
            <tr class="tong">
              <td colspan="4" class="phai">TỔNG CỘNG</td>
              <td class="phai"><xsl:value-of select="sum($ctNhap/SoLuong)"/></td>
              <td class="phai">
                <xsl:variable name="t"><xsl:call-template name="tongTien"><xsl:with-param name="ds" select="$ctNhap"/></xsl:call-template></xsl:variable>
                <xsl:call-template name="tien"><xsl:with-param name="giaTri" select="number($t)"/></xsl:call-template>
              </td>
              <td class="phai"><xsl:value-of select="sum($ctXuat/SoLuong)"/></td>
              <td class="phai">
                <xsl:variable name="t"><xsl:call-template name="tongTien"><xsl:with-param name="ds" select="$ctXuat"/></xsl:call-template></xsl:variable>
                <xsl:call-template name="tien"><xsl:with-param name="giaTri" select="number($t)"/></xsl:call-template>
              </td>
              <td class="phai"><xsl:value-of select="sum(/DuLieu/DanhSachHangHoa/HangHoa/SoLuongTon)"/></td>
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
