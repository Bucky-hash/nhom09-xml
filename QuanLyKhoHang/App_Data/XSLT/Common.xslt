<?xml version="1.0" encoding="utf-8"?>
<!--
  Common.xslt - Các template dùng chung cho mọi báo cáo XSLT
  (được nạp vào các file khác bằng xsl:include)
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <!-- Định dạng số kiểu Việt Nam: 1.290.000 -->
  <xsl:decimal-format name="vn" decimal-separator="," grouping-separator="."/>

  <!-- Bảng chữ dùng để tìm kiếm không phân biệt hoa/thường (có dấu tiếng Việt) -->
  <xsl:variable name="HOA" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ'"/>
  <xsl:variable name="THUONG" select="'abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ'"/>

  <!-- Định dạng tiền -->
  <xsl:template name="tien">
    <xsl:param name="giaTri"/>
    <xsl:value-of select="format-number($giaTri, '#.##0', 'vn')"/>
  </xsl:template>

  <!-- Chuyển ngày yyyy-MM-dd thành dd/MM/yyyy -->
  <xsl:template name="ngay">
    <xsl:param name="giaTri"/>
    <xsl:value-of select="concat(substring($giaTri, 9, 2), '/', substring($giaTri, 6, 2), '/', substring($giaTri, 1, 4))"/>
  </xsl:template>

  <!-- CSS chung cho trang báo cáo -->
  <xsl:template name="css">
    <style>
      * { box-sizing: border-box; }
      body { font-family: "Segoe UI", Arial, sans-serif; color: #1f2937; margin: 0; background: #eef1f5; }
      .trang { max-width: 1100px; margin: 24px auto; background: #fff; padding: 36px 44px; box-shadow: 0 2px 12px rgba(0,0,0,.08); }
      .dau-trang { display: flex; justify-content: space-between; font-size: 13px; color: #4b5563; border-bottom: 2px solid #1e3a5f; padding-bottom: 10px; }
      .dau-trang b { color: #1e3a5f; }
      h1 { text-align: center; color: #1e3a5f; font-size: 24px; margin: 26px 0 4px; letter-spacing: .5px; }
      .mo-ta { text-align: center; color: #6b7280; font-size: 13px; margin-bottom: 18px; }
      table { width: 100%; border-collapse: collapse; font-size: 13.5px; margin-top: 10px; }
      th { background: #1e3a5f; color: #fff; padding: 8px 6px; font-weight: 600; border: 1px solid #1e3a5f; }
      td { border: 1px solid #d1d5db; padding: 7px 6px; }
      tr:nth-child(even) td { background: #f8fafc; }
      .phai { text-align: right; } .giua { text-align: center; }
      .canh-bao td { background: #fff4e5 !important; }
      .nhan { display: inline-block; padding: 2px 8px; border-radius: 10px; font-size: 12px; }
      .nhan-do { background: #fde2e1; color: #b42318; } .nhan-xanh { background: #dcfce7; color: #166534; }
      .tong td { font-weight: 700; background: #e8eef6 !important; }
      .thong-tin { display: grid; grid-template-columns: 1fr 1fr; gap: 6px 30px; font-size: 14px; margin: 10px 0 6px; }
      .ky { display: flex; justify-content: space-around; margin-top: 40px; text-align: center; font-size: 14px; }
      .ky i { color: #6b7280; font-size: 12px; }
      .rong { text-align: center; color: #9ca3af; padding: 20px; }
      .nut { position: fixed; right: 24px; bottom: 24px; background: #1e3a5f; color: #fff; border: 0; padding: 10px 18px; border-radius: 6px; cursor: pointer; font-size: 14px; }
      @media print { body { background: #fff; } .trang { box-shadow: none; margin: 0; } .nut { display: none; } }
    </style>
  </xsl:template>

  <!-- Phần đầu trang báo cáo -->
  <xsl:template name="dauTrang">
    <div class="dau-trang">
      <div><b>KHO HÀNG NHÓM 09</b><br/>Web quản lý kho hàng - Công nghệ XML</div>
      <div style="text-align:right">Ngày in: <xsl:value-of select="/DuLieu/@NgayIn"/><br/>Người in: <xsl:value-of select="/DuLieu/@NguoiIn"/></div>
    </div>
  </xsl:template>

  <!-- Phần chữ ký + nút in -->
  <xsl:template name="chanTrang">
    <xsl:param name="ben1" select="'Người lập phiếu'"/>
    <xsl:param name="ben2" select="'Thủ kho'"/>
    <div class="ky">
      <div><b><xsl:value-of select="$ben1"/></b><br/><i>(Ký, ghi rõ họ tên)</i></div>
      <div><b><xsl:value-of select="$ben2"/></b><br/><i>(Ký, ghi rõ họ tên)</i></div>
    </div>
    <button class="nut" onclick="window.print()">In báo cáo</button>
  </xsl:template>

</xsl:stylesheet>
