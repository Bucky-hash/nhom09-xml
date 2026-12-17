using System.Security.Cryptography;
using System.Text;
using QuanLyKhoHang.Models;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Services
{
    /// <summary>Xác thực người dùng dựa trên file TaiKhoan.xml (mật khẩu lưu dạng băm SHA-256).</summary>
    public class TaiKhoanService
    {
        private readonly XmlDataService _xml;
        public TaiKhoanService(XmlDataService xml) => _xml = xml;

        public static string MaHoa(string matKhau) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(matKhau))).ToLowerInvariant();

        /// <summary>Tìm tài khoản bằng XPath: /DanhSachTaiKhoan/TaiKhoan[TenDangNhap='..' and MatKhau='..']</summary>
        public TaiKhoan? DangNhap(string tenDangNhap, string matKhau)
        {
            string dk = $"TenDangNhap={XmlDataService.XPathChuoi(tenDangNhap.Trim())} and MatKhau='{MaHoa(matKhau)}'";
            var tk = _xml.DocTatCa<TaiKhoan>(B.TaiKhoan, dk).FirstOrDefault();
            if (tk != null)
                tk.HoTen = _xml.TimTheoKhoa<NhanVien>(B.NhanVien, tk.MaNV)?.HoTen ?? tk.TenDangNhap;
            return tk;
        }

        public void DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            var tk = _xml.TimTheoKhoa<TaiKhoan>(B.TaiKhoan, tenDangNhap)
                     ?? throw new LoiDuLieuException("Không tìm thấy tài khoản.");
            if (tk.MatKhau != MaHoa(matKhauCu))
                throw new LoiDuLieuException("Mật khẩu hiện tại không đúng.");
            tk.MatKhau = MaHoa(matKhauMoi);
            _xml.Sua(B.TaiKhoan, tk);
        }
    }
}
