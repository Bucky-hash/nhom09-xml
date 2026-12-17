# Web quản lý kho hàng – Đồ án môn Công nghệ XML (Nhóm 09)

Ứng dụng web ASP.NET Core MVC (.NET 8) quản lý kho hàng, **dữ liệu lưu trong các file XML**,
kiểm tra hợp lệ bằng **XSD**, hiển thị báo cáo lên trình duyệt bằng **XSLT** và đồng bộ hai chiều
với **CSDL SQL Server**.

| MSSV | Họ tên |
|---|---|
| 2415053122114 | Đinh Xuân Hoàng |
| 2415053122130 | Nguyễn Bảo Phúc |
| 2415053122139 | Phạm Nhật Thịnh |

## Yêu cầu
- Visual Studio 2022 (workload *ASP.NET and web development*) – có sẵn .NET 8 SDK và SQL Server Express LocalDB
- (hoặc) .NET 8 SDK + SQL Server bất kỳ

## Cách chạy
1. Mở `QuanLyKhoHang.sln` bằng Visual Studio 2022.
2. (Tùy chọn – chỉ cần cho chức năng Database ⇄ XML) Mở SQL Server Management Studio hoặc
   *View → SQL Server Object Explorer*, kết nối `(localdb)\MSSQLLocalDB` và chạy file `Database/QuanLyKhoHang.sql`.
   Nếu dùng SQL Server khác, sửa chuỗi kết nối `QuanLyKho` trong `QuanLyKhoHang/appsettings.json`.
3. Nhấn **F5**. Trình duyệt mở `http://localhost:5052`.

Chạy bằng dòng lệnh: `cd QuanLyKhoHang && dotnet run`

### Tài khoản dùng thử
| Tài khoản | Mật khẩu | Quyền |
|---|---|---|
| admin | admin123 | Admin (toàn quyền) |
| thukho | 123456 | Nhân viên kho |
| nhanvien | 123456 | Nhân viên kho |

## Cấu trúc thư mục
```
QuanLyKhoHang/
├── Database/
│   ├── QuanLyKhoHang.sql            # tạo CSDL + dữ liệu mẫu (SQL Server)
│   └── MinhHoa_XML_SQLServer.sql    # minh họa FOR XML, nodes(), value(), query()
└── QuanLyKhoHang/
    ├── App_Data/
    │   ├── XML/   # 9 file dữ liệu: HangHoa.xml, PhieuNhap.xml, ...
    │   ├── XSD/   # 9 lược đồ tương ứng (kiểu dữ liệu, pattern, xs:key)
    │   └── XSLT/  # 7 bảng định kiểu hiển thị báo cáo/phiếu in
    ├── Services/
    │   ├── XmlDataService.cs   # đọc/thêm/sửa/xóa/tìm kiếm bằng DOM + XPath, kiểm tra XSD
    │   ├── XsltService.cs      # biến đổi XML → HTML bằng XslCompiledTransform
    │   ├── DatabaseService.cs  # SQL Server ⇄ XML
    │   ├── KhoService.cs       # nghiệp vụ nhập/xuất, cập nhật tồn kho
    │   └── TaiKhoanService.cs  # đăng nhập, đổi mật khẩu (SHA-256)
    ├── Controllers/ Views/ Models/ wwwroot/
```

## Chức năng chính
- Đăng nhập, phân quyền Admin / Nhân viên, đổi mật khẩu
- Quản lý hàng hóa, loại hàng, nhà cung cấp, nhân viên, tài khoản (thêm – sửa – xóa – tìm kiếm)
- Lập phiếu nhập (cộng tồn), phiếu xuất (kiểm tra đủ hàng, trừ tồn), hủy phiếu (hoàn tác tồn kho)
- Cảnh báo hàng sắp hết, trang tổng quan
- Báo cáo XSLT: tồn kho, thống kê nhập-xuất-tồn theo kỳ, in phiếu nhập/xuất, danh sách NCC/nhân viên
- Hệ thống: kiểm tra hợp lệ toàn bộ file XML theo XSD, xem mã nguồn XML/XSD/XSLT,
  **Database → XML** (FOR XML PATH) và **XML → Database** (xml.nodes / xml.value)
