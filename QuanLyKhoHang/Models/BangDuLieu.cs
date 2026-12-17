namespace QuanLyKhoHang.Models
{
    /// <summary>Mô tả một cột: tên phần tử XML = tên cột SQL, kiểu SQL dùng khi đọc XML vào CSDL.</summary>
    public record Cot(string Ten, string KieuSql);

    /// <summary>
    /// Mô tả một "bảng" dữ liệu: tương ứng 1 bảng SQL Server, 1 file XML và 1 file XSD.
    /// Ví dụ HangHoa: file App_Data/XML/HangHoa.xml có gốc &lt;DanhSachHangHoa&gt;,
    /// mỗi bản ghi là một phần tử &lt;HangHoa&gt;.
    /// </summary>
    public class Bang
    {
        public string Ten { get; }            // tên bảng = tên phần tử bản ghi = tên file
        public string Goc { get; }            // tên phần tử gốc của file XML
        public string TieuDe { get; }         // tên hiển thị
        public string[] Khoa { get; }         // khóa chính (có thể nhiều cột)
        public Cot[] Cot { get; }             // các cột theo đúng thứ tự trong XSD (xs:sequence)
        public string? TienToMa { get; }      // tiền tố mã tự sinh: HH, PN...
        public int DoDaiSo { get; }           // số chữ số phần đuôi mã: HH001 -> 3

        public Bang(string ten, string goc, string tieuDe, string[] khoa, Cot[] cot, string? tienTo = null, int doDaiSo = 0)
        {
            Ten = ten; Goc = goc; TieuDe = tieuDe; Khoa = khoa; Cot = cot; TienToMa = tienTo; DoDaiSo = doDaiSo;
        }

        /// <summary>Đường dẫn XPath tới tất cả bản ghi: /DanhSachHangHoa/HangHoa</summary>
        public string XPath => $"/{Goc}/{Ten}";
    }

    /// <summary>Danh mục 9 bảng của hệ thống, sắp theo thứ tự khóa ngoại (bảng cha trước).</summary>
    public static class DanhMucBang
    {
        public static readonly Bang LoaiHang = new("LoaiHang", "DanhSachLoaiHang", "Loại hàng", new[] { "MaLoai" }, new[] {
            new Cot("MaLoai", "varchar(10)"), new Cot("TenLoai", "nvarchar(100)"), new Cot("MoTa", "nvarchar(255)") }, "LH", 2);

        public static readonly Bang NhaCungCap = new("NhaCungCap", "DanhSachNhaCungCap", "Nhà cung cấp", new[] { "MaNCC" }, new[] {
            new Cot("MaNCC", "varchar(10)"), new Cot("TenNCC", "nvarchar(150)"), new Cot("DiaChi", "nvarchar(255)"),
            new Cot("SoDienThoai", "varchar(11)"), new Cot("Email", "varchar(100)") }, "NCC", 2);

        public static readonly Bang NhanVien = new("NhanVien", "DanhSachNhanVien", "Nhân viên", new[] { "MaNV" }, new[] {
            new Cot("MaNV", "varchar(10)"), new Cot("HoTen", "nvarchar(100)"), new Cot("GioiTinh", "nvarchar(5)"),
            new Cot("NgaySinh", "date"), new Cot("SoDienThoai", "varchar(11)"), new Cot("DiaChi", "nvarchar(255)"),
            new Cot("ChucVu", "nvarchar(50)") }, "NV", 2);

        public static readonly Bang TaiKhoan = new("TaiKhoan", "DanhSachTaiKhoan", "Tài khoản", new[] { "TenDangNhap" }, new[] {
            new Cot("TenDangNhap", "varchar(30)"), new Cot("MatKhau", "varchar(64)"), new Cot("MaNV", "varchar(10)"),
            new Cot("Quyen", "varchar(10)") });

        public static readonly Bang HangHoa = new("HangHoa", "DanhSachHangHoa", "Hàng hóa", new[] { "MaHang" }, new[] {
            new Cot("MaHang", "varchar(10)"), new Cot("TenHang", "nvarchar(150)"), new Cot("MaLoai", "varchar(10)"),
            new Cot("DonViTinh", "nvarchar(20)"), new Cot("DonGia", "decimal(18,0)"), new Cot("SoLuongTon", "int"),
            new Cot("MucTonToiThieu", "int") }, "HH", 3);

        public static readonly Bang PhieuNhap = new("PhieuNhap", "DanhSachPhieuNhap", "Phiếu nhập", new[] { "MaPN" }, new[] {
            new Cot("MaPN", "varchar(10)"), new Cot("NgayNhap", "date"), new Cot("MaNCC", "varchar(10)"),
            new Cot("MaNV", "varchar(10)"), new Cot("GhiChu", "nvarchar(255)") }, "PN", 3);

        public static readonly Bang ChiTietPhieuNhap = new("ChiTietPhieuNhap", "DanhSachChiTietPhieuNhap", "Chi tiết phiếu nhập",
            new[] { "MaPN", "MaHang" }, new[] {
            new Cot("MaPN", "varchar(10)"), new Cot("MaHang", "varchar(10)"), new Cot("SoLuong", "int"),
            new Cot("DonGiaNhap", "decimal(18,0)") });

        public static readonly Bang PhieuXuat = new("PhieuXuat", "DanhSachPhieuXuat", "Phiếu xuất", new[] { "MaPX" }, new[] {
            new Cot("MaPX", "varchar(10)"), new Cot("NgayXuat", "date"), new Cot("MaNV", "varchar(10)"),
            new Cot("NoiNhan", "nvarchar(255)"), new Cot("GhiChu", "nvarchar(255)") }, "PX", 3);

        public static readonly Bang ChiTietPhieuXuat = new("ChiTietPhieuXuat", "DanhSachChiTietPhieuXuat", "Chi tiết phiếu xuất",
            new[] { "MaPX", "MaHang" }, new[] {
            new Cot("MaPX", "varchar(10)"), new Cot("MaHang", "varchar(10)"), new Cot("SoLuong", "int"),
            new Cot("DonGiaXuat", "decimal(18,0)") });

        /// <summary>Thứ tự cha → con (dùng khi INSERT); đảo ngược khi DELETE.</summary>
        public static readonly Bang[] TatCa = {
            LoaiHang, NhaCungCap, NhanVien, TaiKhoan, HangHoa, PhieuNhap, ChiTietPhieuNhap, PhieuXuat, ChiTietPhieuXuat };

        public static Bang? Lay(string? ten) =>
            TatCa.FirstOrDefault(b => string.Equals(b.Ten, ten, StringComparison.OrdinalIgnoreCase));
    }
}
