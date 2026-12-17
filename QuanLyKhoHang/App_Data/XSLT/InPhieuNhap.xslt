<?xml version="1.0" encoding="utf-8"?>
<!--
  InPhieuNhap.xslt - In phiếu nhập kho theo mã phiếu (tham số maPN)
  Ghép dữ liệu bằng xsl:key: chi tiết → hàng hóa, phiếu → nhân viên, phiếu → nhà cung cấp
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:include href="Common.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="yes"/>

  <xsl:param name="maPN" select="''"/>

  <xsl:key name="hang" match="HangHoa" use="MaHang"/>
  <xsl:key name="nhanVien" match="NhanVien" use="MaNV"/>
  <xsl:key name="ncc" match="NhaCungCap" use="MaNCC"/>

  <xsl:variable name="phieu" select="/DuLieu/DanhSachPhieuNhap/PhieuNhap[MaPN = $maPN]"/>
  <xsl:variable name="dong" select="/DuLieu/DanhSachChiTietPhieuNhap/ChiTietPhieuNhap[MaPN = $maPN]"/>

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
    <xsl:text disable-output-escaping="yes">&lt;!DOCTYPE html&gt;</xsl:text>
    <html lang="vi">
      <head>
        <meta charset="utf-8"/>
        <title>PHIẾU NHẬP KHO <xsl:value-of select="$maPN"/></title>
        <xsl:call-template name="css"/>
      </head>
      <body>
        <div class="trang">
          <xsl:call-template name="dauTrang"/>
          <xsl:choose>
            <xsl:when test="not($phieu)">
              <h1>PHIẾU NHẬP KHO</h1>
              <p class="rong">Không tìm thấy phiếu có mã "<xsl:value-of select="$maPN"/>".</p>
            </xsl:when>
            <xsl:otherwise>
              <xsl:for-each select="$phieu">
                <h1>PHIẾU NHẬP KHO</h1>
                <div class="mo-ta">Số phiếu: <b><xsl:value-of select="MaPN"/></b> — Ngày
                  <xsl:call-template name="ngay"><xsl:with-param name="giaTri" select="NgayNhap"/></xsl:call-template>
                </div>
                <div class="thong-tin">
                  <div>Nhà cung cấp: <b><xsl:value-of select="key('ncc', MaNCC)/TenNCC"/></b></div>
                  <div>Điện thoại NCC: <xsl:value-of select="key('ncc', MaNCC)/SoDienThoai"/></div>
                  <div>Địa chỉ NCC: <xsl:value-of select="key('ncc', MaNCC)/DiaChi"/></div>
                  <div>Người lập phiếu: <b><xsl:value-of select="key('nhanVien', MaNV)/HoTen"/></b> (<xsl:value-of select="MaNV"/>)</div>
                  <div>Ghi chú: <xsl:value-of select="GhiChu"/></div>
                </div>
              </xsl:for-each>
              <table>
                <tr><th>STT</th><th>Mã hàng</th><th>Tên hàng</th><th>ĐVT</th><th>Số lượng</th><th>Đơn giá nhập</th><th>Thành tiền</th></tr>
                <xsl:for-each select="$dong">
                  <xsl:sort select="MaHang"/>
                  <tr>
                    <td class="giua"><xsl:value-of select="position()"/></td>
                    <td><xsl:value-of select="MaHang"/></td>
                    <td><xsl:value-of select="key('hang', MaHang)/TenHang"/></td>
                    <td class="giua"><xsl:value-of select="key('hang', MaHang)/DonViTinh"/></td>
                    <td class="phai"><xsl:value-of select="SoLuong"/></td>
                    <td class="phai"><xsl:call-template name="tien"><xsl:with-param name="giaTri" select="DonGiaNhap"/></xsl:call-template></td>
                    <td class="phai"><xsl:call-template name="tien"><xsl:with-param name="giaTri" select="SoLuong * DonGiaNhap"/></xsl:call-template></td>
                  </tr>
                </xsl:for-each>
                <tr class="tong">
                  <td colspan="4" class="phai">TỔNG CỘNG</td>
                  <td class="phai"><xsl:value-of select="sum($dong/SoLuong)"/></td>
                  <td></td>
                  <td class="phai">
                    <xsl:variable name="tong"><xsl:call-template name="tongTien"><xsl:with-param name="ds" select="$dong"/></xsl:call-template></xsl:variable>
                    <xsl:call-template name="tien"><xsl:with-param name="giaTri" select="number($tong)"/></xsl:call-template> đ
                  </td>
                </tr>
              </table>
              <xsl:call-template name="chanTrang">
                <xsl:with-param name="ben1" select="'Người giao hàng'"/>
                <xsl:with-param name="ben2" select="'Thủ kho'"/>
              </xsl:call-template>
            </xsl:otherwise>
          </xsl:choose>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
