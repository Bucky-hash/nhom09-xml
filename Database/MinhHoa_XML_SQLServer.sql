/* =============================================================
   Minh họa các lệnh XML của SQL Server dùng trong đồ án
   (chạy sau khi đã chạy QuanLyKhoHang.sql)
   ============================================================= */
USE QuanLyKhoHang;
GO

-- 1) Database -> XML: FOR XML PATH + ROOT (đúng cấu trúc file HangHoa.xml)
SELECT MaHang, TenHang, MaLoai, DonViTinh, DonGia, SoLuongTon, MucTonToiThieu
FROM HangHoa
ORDER BY MaHang
FOR XML PATH('HangHoa'), ROOT('DanhSachHangHoa');
GO

-- 2) XML lồng nhau: mỗi phiếu nhập kèm các dòng chi tiết
SELECT pn.MaPN AS '@MaPN', pn.NgayNhap, ncc.TenNCC,
       (SELECT ct.MaHang, h.TenHang, ct.SoLuong, ct.DonGiaNhap
        FROM ChiTietPhieuNhap ct JOIN HangHoa h ON h.MaHang = ct.MaHang
        WHERE ct.MaPN = pn.MaPN
        FOR XML PATH('Dong'), TYPE) AS ChiTiet
FROM PhieuNhap pn JOIN NhaCungCap ncc ON ncc.MaNCC = pn.MaNCC
FOR XML PATH('PhieuNhap'), ROOT('DanhSachPhieuNhap');
GO

-- 3) XML -> Database: đọc XML bằng nodes() và value() (cách ứng dụng dùng để cập nhật CSDL)
DECLARE @x XML = N'
<DanhSachLoaiHang>
  <LoaiHang><MaLoai>LH90</MaLoai><TenLoai>Loại thử nghiệm</TenLoai><MoTa>Chỉ để minh họa</MoTa></LoaiHang>
</DanhSachLoaiHang>';

SELECT T.c.value('(MaLoai/text())[1]',  'varchar(10)')   AS MaLoai,
       T.c.value('(TenLoai/text())[1]', 'nvarchar(100)') AS TenLoai,
       T.c.value('(MoTa/text())[1]',    'nvarchar(255)') AS MoTa
FROM @x.nodes('/DanhSachLoaiHang/LoaiHang') AS T(c);
GO

-- 4) Truy vấn XPath trên cột XML: hàng sắp hết (tồn <= mức tối thiểu)
DECLARE @kho XML = (SELECT * FROM HangHoa FOR XML PATH('HangHoa'), ROOT('DanhSachHangHoa'), TYPE);
SELECT @kho.query('/DanhSachHangHoa/HangHoa[(SoLuongTon[1] cast as xs:int?) <= (MucTonToiThieu[1] cast as xs:int?)]') AS HangSapHet;
GO
