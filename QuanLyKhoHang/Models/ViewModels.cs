using System.ComponentModel.DataAnnotations;
using QuanLyKhoHang.Services;

namespace QuanLyKhoHang.Models
{
    public class DangNhapVM
    {
        [Display(Name = "Tên đăng nhập")]
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        public string TenDangNhap { get; set; } = "";

        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; } = "";

        public string? ReturnUrl { get; set; }
    }

    public class DoiMatKhauVM
    {
        [Display(Name = "Mật khẩu hiện tại")]
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại")]
        [DataType(DataType.Password)]
        public string MatKhauCu { get; set; } = "";

        [Display(Name = "Mật khẩu mới")]
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Mật khẩu mới phải từ 6 ký tự")]
        [DataType(DataType.Password)]
        public string MatKhauMoi { get; set; } = "";

        [Display(Name = "Nhập lại mật khẩu mới")]
        [Compare(nameof(MatKhauMoi), ErrorMessage = "Mật khẩu nhập lại không khớp")]
        [DataType(DataType.Password)]
        public string XacNhan { get; set; } = "";
    }

    public class TaiKhoanFormVM
    {
        public bool LaSua { get; set; }
        public TaiKhoan TaiKhoan { get; set; } = new();

        [Display(Name = "Mật khẩu")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 ký tự")]
        [DataType(DataType.Password)]
        public string? MatKhau { get; set; }
    }

    /// <summary>Một dòng hàng trên phiếu nhập / phiếu xuất (form nhập liệu).</summary>
    public class DongPhieu
    {
        public string? MaHang { get; set; }
        [Range(1, 1_000_000, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int SoLuong { get; set; } = 1;
        [Range(0, 1_000_000_000_000, ErrorMessage = "Đơn giá phải ≥ 0")]
        public decimal DonGia { get; set; }
    }

    public class PhieuNhapFormVM
    {
        [Display(Name = "Ngày nhập")]
        [Required(ErrorMessage = "Vui lòng chọn ngày nhập")]
        [DataType(DataType.Date)]
        public DateTime NgayNhap { get; set; } = DateTime.Today;

        [Display(Name = "Nhà cung cấp")]
        [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp")]
        public string MaNCC { get; set; } = "";

        [Display(Name = "Ghi chú")]
        [StringLength(255)]
        public string? GhiChu { get; set; }

        public List<DongPhieu> Dong { get; set; } = new() { new DongPhieu() };
    }

    public class PhieuXuatFormVM
    {
        [Display(Name = "Ngày xuất")]
        [Required(ErrorMessage = "Vui lòng chọn ngày xuất")]
        [DataType(DataType.Date)]
        public DateTime NgayXuat { get; set; } = DateTime.Today;

        [Display(Name = "Nơi nhận")]
        [Required(ErrorMessage = "Vui lòng nhập nơi nhận hàng")]
        [StringLength(255)]
        public string NoiNhan { get; set; } = "";

        [Display(Name = "Ghi chú")]
        [StringLength(255)]
        public string? GhiChu { get; set; }

        public List<DongPhieu> Dong { get; set; } = new() { new DongPhieu() };
    }

    public record HoatDong(string Loai, string Ma, DateTime Ngay, string DoiTac, decimal TongTien);
    public record TonTheoLoai(string TenLoai, int SoMatHang, int SoLuong, decimal GiaTri);

    public class TrangChuVM
    {
        public int TongMatHang { get; set; }
        public int TongSoLuongTon { get; set; }
        public decimal TongGiaTriTon { get; set; }
        public int SoNhaCungCap { get; set; }
        public int SoPhieuNhapThang { get; set; }
        public int SoPhieuXuatThang { get; set; }
        public decimal GiaTriNhapThang { get; set; }
        public decimal GiaTriXuatThang { get; set; }
        public List<HangHoa> HangSapHet { get; set; } = new();
        public List<TonTheoLoai> TonTheoLoai { get; set; } = new();
        public List<HoatDong> HoatDongGanDay { get; set; } = new();
    }

    public class TrangThaiFile
    {
        public Bang Bang { get; set; } = null!;
        public bool TonTai { get; set; }
        public long KichThuoc { get; set; }
        public DateTime? SuaLuc { get; set; }
        public int SoBanGhi { get; set; }
        public List<string> Loi { get; set; } = new();
        public bool HopLe => TonTai && Loi.Count == 0;
    }

    public class HeThongVM
    {
        public List<TrangThaiFile> CacFile { get; set; } = new();
        public string ChuoiKetNoi { get; set; } = "";
        public bool? KetNoiDuoc { get; set; }
        public string? LoiKetNoi { get; set; }
        public List<KetQuaBang> SoDongCsdl { get; set; } = new();
        public string? TieuDeKetQua { get; set; }
        public List<KetQuaBang> KetQua { get; set; } = new();
        public List<string> ChiTietLoi { get; set; } = new();
        public bool DaKiemTra { get; set; }
    }
}
