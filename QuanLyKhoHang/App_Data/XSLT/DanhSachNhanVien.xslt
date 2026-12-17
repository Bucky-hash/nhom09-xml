<?xml version="1.0" encoding="utf-8"?>
<!--
  DanhSachNhanVien.xslt - Danh sách nhân viên, tài khoản và số phiếu đã lập
  Tham số: tuKhoa (tìm theo mã, họ tên, chức vụ, số điện thoại)
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:include href="Common.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="tuKhoa" select="''"/>

  <xsl:key name="taiKhoan" match="TaiKhoan" use="MaNV"/>

  <xsl:template match="/">
    <xsl:variable name="ds" select="/DuLieu/DanhSachNhanVien/NhanVien[$tuKhoa = ''
        or contains(translate(concat(MaNV, ' ', HoTen, ' ', ChucVu, ' ', SoDienThoai), $HOA, $THUONG), $tuKhoa)]"/>
    <xsl:text disable-output-escaping="yes">&lt;!DOCTYPE html&gt;</xsl:text>
    <html lang="vi">
      <head><meta charset="utf-8"/><title>Danh sách nhân viên</title><xsl:call-template name="css"/></head>
      <body>
        <div class="trang">
          <xsl:call-template name="dauTrang"/>
          <h1>DANH SÁCH NHÂN VIÊN KHO</h1>
          <div class="mo-ta">
            <xsl:if test="$tuKhoa != ''">Kết quả tìm "<xsl:value-of select="$tuKhoa"/>" — </xsl:if>
            <xsl:value-of select="count($ds)"/> nhân viên
            (<xsl:value-of select="count($ds[GioiTinh = 'Nam'])"/> nam, <xsl:value-of select="count($ds[GioiTinh = 'Nữ'])"/> nữ)
          </div>
          <table>
            <tr><th>STT</th><th>Mã NV</th><th>Họ tên</th><th>Giới tính</th><th>Ngày sinh</th><th>Điện thoại</th><th>Địa chỉ</th><th>Chức vụ</th><th>Tài khoản</th><th>Phiếu nhập / xuất</th></tr>
            <xsl:for-each select="$ds">
              <xsl:sort select="MaNV"/>
              <xsl:variable name="ma" select="MaNV"/>
              <tr>
                <td class="giua"><xsl:value-of select="position()"/></td>
                <td><xsl:value-of select="MaNV"/></td>
                <td><b><xsl:value-of select="HoTen"/></b></td>
                <td class="giua"><xsl:value-of select="GioiTinh"/></td>
                <td class="giua"><xsl:call-template name="ngay"><xsl:with-param name="giaTri" select="NgaySinh"/></xsl:call-template></td>
                <td><xsl:value-of select="SoDienThoai"/></td>
                <td><xsl:value-of select="DiaChi"/></td>
                <td><xsl:value-of select="ChucVu"/></td>
                <td class="giua">
                  <xsl:choose>
                    <xsl:when test="key('taiKhoan', MaNV)">
                      <xsl:value-of select="key('taiKhoan', MaNV)/TenDangNhap"/>
                      <xsl:if test="key('taiKhoan', MaNV)/Quyen = 'Admin'"> <span class="nhan nhan-do">Admin</span></xsl:if>
                    </xsl:when>
                    <xsl:otherwise><i style="color:#9ca3af">chưa có</i></xsl:otherwise>
                  </xsl:choose>
                </td>
                <td class="giua">
                  <xsl:value-of select="count(/DuLieu/DanhSachPhieuNhap/PhieuNhap[MaNV = $ma])"/> /
                  <xsl:value-of select="count(/DuLieu/DanhSachPhieuXuat/PhieuXuat[MaNV = $ma])"/>
                </td>
              </tr>
            </xsl:for-each>
            <xsl:if test="not($ds)"><tr><td colspan="10" class="rong">Không tìm thấy nhân viên phù hợp.</td></tr></xsl:if>
          </table>
          <button class="nut" onclick="window.print()">In danh sách</button>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
