<?xml version="1.0" encoding="utf-8"?>
<!--
  DanhSachNhaCungCap.xslt - Danh sách nhà cung cấp kèm số phiếu nhập và tổng giá trị đã nhập
  Tham số: tuKhoa (tìm theo mã, tên, địa chỉ, số điện thoại - không phân biệt hoa thường)
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:include href="Common.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="tuKhoa" select="''"/>

  <xsl:key name="ctTheoPhieu" match="ChiTietPhieuNhap" use="MaPN"/>

  <xsl:template name="tongTien">
    <xsl:param name="ds"/>
    <xsl:param name="tong" select="0"/>
    <xsl:choose>
      <xsl:when test="$ds">
        <xsl:call-template name="tongTien">
          <xsl:with-param name="ds" select="$ds[position() &gt; 1]"/>
          <xsl:with-param name="tong" select="$tong + $ds[1]/SoLuong * $ds[1]/DonGiaNhap"/>
        </xsl:call-template>
      </xsl:when>
      <xsl:otherwise><xsl:value-of select="$tong"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template match="/">
    <xsl:variable name="ds" select="/DuLieu/DanhSachNhaCungCap/NhaCungCap[$tuKhoa = ''
        or contains(translate(concat(MaNCC, ' ', TenNCC, ' ', DiaChi, ' ', SoDienThoai), $HOA, $THUONG), $tuKhoa)]"/>
    <xsl:text disable-output-escaping="yes">&lt;!DOCTYPE html&gt;</xsl:text>
    <html lang="vi">
      <head><meta charset="utf-8"/><title>Danh sách nhà cung cấp</title><xsl:call-template name="css"/></head>
      <body>
        <div class="trang">
          <xsl:call-template name="dauTrang"/>
          <h1>DANH SÁCH NHÀ CUNG CẤP</h1>
          <div class="mo-ta">
            <xsl:if test="$tuKhoa != ''">Kết quả tìm "<xsl:value-of select="$tuKhoa"/>" — </xsl:if>
            <xsl:value-of select="count($ds)"/> nhà cung cấp
          </div>
          <table>
            <tr><th>STT</th><th>Mã NCC</th><th>Tên nhà cung cấp</th><th>Địa chỉ</th><th>Điện thoại</th><th>Email</th><th>Số phiếu nhập</th><th>Tổng giá trị nhập</th></tr>
            <xsl:for-each select="$ds">
              <xsl:sort select="TenNCC"/>
              <xsl:variable name="ma" select="MaNCC"/>
              <xsl:variable name="phieu" select="/DuLieu/DanhSachPhieuNhap/PhieuNhap[MaNCC = $ma]"/>
              <tr>
                <td class="giua"><xsl:value-of select="position()"/></td>
                <td><xsl:value-of select="MaNCC"/></td>
                <td><b><xsl:value-of select="TenNCC"/></b></td>
                <td><xsl:value-of select="DiaChi"/></td>
                <td><xsl:value-of select="SoDienThoai"/></td>
                <td><xsl:value-of select="Email"/></td>
                <td class="giua"><xsl:value-of select="count($phieu)"/></td>
                <td class="phai">
                  <xsl:variable name="t"><xsl:call-template name="tongTien"><xsl:with-param name="ds" select="key('ctTheoPhieu', $phieu/MaPN)"/></xsl:call-template></xsl:variable>
                  <xsl:call-template name="tien"><xsl:with-param name="giaTri" select="number($t)"/></xsl:call-template>
                </td>
              </tr>
            </xsl:for-each>
            <xsl:if test="not($ds)"><tr><td colspan="8" class="rong">Không tìm thấy nhà cung cấp phù hợp.</td></tr></xsl:if>
          </table>
          <button class="nut" onclick="window.print()">In danh sách</button>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
