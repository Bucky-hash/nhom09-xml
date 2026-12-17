using System.ComponentModel.DataAnnotations;

namespace QuanLyKhoHang.Models
{
    /// <summary>Đánh dấu thuộc tính chỉ để hiển thị, không ghi ra file XML.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class KhongLuuAttribute : Attribute { }

    public class LoaiHang
    {
        [Display(Name = "Mã loại")]
        public string MaLoai { get; set; } = "";

        [Display(Name = "Tên loại hàng")]
        [Required(ErrorMessage = "Vui lòng nhập tên loại hàng")]
        [StringLength(100, ErrorMessage = "Tên loại tối đa 100 ký tự")]
        public string TenLoai { get; set; } = "";

        [Display(Name = "Mô tả")]
        [StringLength(255, ErrorMessage = "Mô tả tối đa 255 ký tự")]
        public string? MoTa { get; set; }

        [KhongLuu] public int SoMatHang { get; set; }
    }

    public class NhaCungCap
    {
        [Display(Name = "Mã NCC")]
        public string MaNCC { get; set; } = "";

        [Display(Name = "Tên nhà cung cấp")]
        [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp")]
        [StringLength(150)]
        public string TenNCC { get; set; } = "";

        [Display(Name = "Địa chỉ")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [StringLength(255)]
        public string DiaChi { get; set; } = "";

        [Display(Name = "Số điện thoại")]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng 0 và có 10-11 chữ số")]
        public string SoDienThoai { get; set; } = "";

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100)]
        public string? Email { get; set; }
    }

    public class NhanVien
    {
        [Display(Name = "Mã NV")]
        public string MaNV { get; set; } = "";

        [Display(Name = "Họ tên")]
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        public string HoTen { get; set; } = "";

        [Display(Name = "Giới tính")]
        [Required(ErrorMessage = "Vui lòng chọn giới tính")]
        [RegularExpression("^(Nam|Nữ)$", ErrorMessage = "Giới tính chỉ nhận Nam hoặc Nữ")]
        public string GioiTinh { get; set; } = "Nam";

        [Display(Name = "Ngày sinh")]
        [Required(ErrorMessage = "Vui lòng nhập ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; } = new DateTime(2000, 1, 1);

        [Display(Name = "Số điện thoại")]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng 0 và có 10-11 chữ số")]
        public string SoDienThoai { get; set; } = "";

        [Display(Name = "Địa chỉ")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [StringLength(255)]
        public string DiaChi { get; set; } = "";

        [Display(Name = "Chức vụ")]
        [Required(ErrorMessage = "Vui lòng nhập chức vụ")]
        [StringLength(50)]
        public string ChucVu { get; set; } = "Nhân viên kho";
    }

    public class TaiKhoan
    {
        [Display(Name = "Tên đăng nhập")]
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [RegularExpression("^[A-Za-z0-9_]{3,30}$", ErrorMessage = "Tên đăng nhập 3-30 ký tự, chỉ gồm chữ không dấu, số, dấu _")]
        public string TenDangNhap { get; set; } = "";

        public string MatKhau { get; set; } = "";   // SHA-256

        [Display(Name = "Nhân viên")]
        [Required(ErrorMessage = "Vui lòng chọn nhân viên")]
        public string MaNV { get; set; } = "";

        [Display(Name = "Quyền")]
        [Required]
        [RegularExpression("^(Admin|NhanVien)$", ErrorMessage = "Quyền không hợp lệ")]
        public string Quyen { get; set; } = "NhanVien";

        [KhongLuu] public string? HoTen { get; set; }
    }

    public class HangHoa
    {
        [Display(Name = "Mã hàng")]
        public string MaHang { get; set; } = "";

        [Display(Name = "Tên hàng")]
        [Required(ErrorMessage = "Vui lòng nhập tên hàng")]
        [StringLength(150)]
        public string TenHang { get; set; } = "";

        [Display(Name = "Loại hàng")]
        [Required(ErrorMessage = "Vui lòng chọn loại hàng")]
        public string MaLoai { get; set; } = "";

        [Display(Name = "Đơn vị tính")]
        [Required(ErrorMessage = "Vui lòng nhập đơn vị tính")]
        [StringLength(20)]
        public string DonViTinh { get; set; } = "Cái";

        [Display(Name = "Đơn giá (VNĐ)")]
        [Range(0, 1_000_000_000_000, ErrorMessage = "Đơn giá phải ≥ 0")]
        public decimal DonGia { get; set; }

        [Display(Name = "Số lượng tồn")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn phải ≥ 0")]
        public int SoLuongTon { get; set; }

        [Display(Name = "Mức tồn tối thiểu")]
        [Range(0, int.MaxValue, ErrorMessage = "Mức tồn tối thiểu phải ≥ 0")]
        public int MucTonToiThieu { get; set; }

        [KhongLuu] public string? TenLoai { get; set; }
        public bool SapHet => SoLuongTon <= MucTonToiThieu;
        public decimal GiaTriTon => DonGia * SoLuongTon;
    }

    public class PhieuNhap
    {
        [Display(Name = "Mã phiếu")] public string MaPN { get; set; } = "";
        [Display(Name = "Ngày nhập")] public DateTime NgayNhap { get; set; } = DateTime.Today;
        [Display(Name = "Nhà cung cấp")] public string MaNCC { get; set; } = "";
        [Display(Name = "Nhân viên lập")] public string MaNV { get; set; } = "";
        [Display(Name = "Ghi chú")] public string? GhiChu { get; set; }

        [KhongLuu] public string? TenNCC { get; set; }
        [KhongLuu] public string? TenNV { get; set; }
        [KhongLuu] public List<ChiTietPhieuNhap> ChiTiet { get; set; } = new();
        public decimal TongTien => ChiTiet.Sum(c => c.ThanhTien);
    }

    public class ChiTietPhieuNhap
    {
        public string MaPN { get; set; } = "";
        public string MaHang { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }

        [KhongLuu] public string? TenHang { get; set; }
        [KhongLuu] public string? DonViTinh { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaNhap;
    }

    public class PhieuXuat
    {
        [Display(Name = "Mã phiếu")] public string MaPX { get; set; } = "";
        [Display(Name = "Ngày xuất")] public DateTime NgayXuat { get; set; } = DateTime.Today;
        [Display(Name = "Nhân viên lập")] public string MaNV { get; set; } = "";
        [Display(Name = "Nơi nhận")] public string NoiNhan { get; set; } = "";
        [Display(Name = "Ghi chú")] public string? GhiChu { get; set; }

        [KhongLuu] public string? TenNV { get; set; }
        [KhongLuu] public List<ChiTietPhieuXuat> ChiTiet { get; set; } = new();
        public decimal TongTien => ChiTiet.Sum(c => c.ThanhTien);
    }

    public class ChiTietPhieuXuat
    {
        public string MaPX { get; set; } = "";
        public string MaHang { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGiaXuat { get; set; }

        [KhongLuu] public string? TenHang { get; set; }
        [KhongLuu] public string? DonViTinh { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaXuat;
    }
}
