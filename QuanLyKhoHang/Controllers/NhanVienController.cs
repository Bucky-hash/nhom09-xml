using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NhanVienController : BaseController
    {
        private readonly XmlDataService _xml;
        public NhanVienController(XmlDataService xml) => _xml = xml;

        public IActionResult Index(string? tuKhoa)
        {
            ViewBag.TuKhoa = tuKhoa;
            return View(_xml.TimKiem<NhanVien>(B.NhanVien, tuKhoa, "MaNV", "HoTen", "SoDienThoai", "DiaChi", "ChucVu"));
        }

        public IActionResult Them()
        {
            ViewBag.LaSua = false;
            return View("Form", new NhanVien { MaNV = _xml.TaoMaMoi(B.NhanVien) });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Them(NhanVien m)
        {
            ViewBag.LaSua = false;
            if (!ModelState.IsValid) return View("Form", m);
            try
            {
                m.MaNV = _xml.TaoMaMoi(B.NhanVien);
                _xml.Them(B.NhanVien, m);
                ThanhCong($"Đã thêm nhân viên {m.MaNV} - {m.HoTen}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", m); }
        }

        public IActionResult Sua(string id)
        {
            var m = _xml.TimTheoKhoa<NhanVien>(B.NhanVien, id);
            if (m == null) return NotFound();
            ViewBag.LaSua = true;
            return View("Form", m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Sua(NhanVien m)
        {
            ViewBag.LaSua = true;
            if (!ModelState.IsValid) return View("Form", m);
            try
            {
                _xml.Sua(B.NhanVien, m);
                ThanhCong($"Đã cập nhật nhân viên {m.MaNV}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", m); }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Xoa(string id)
        {
            try
            {
                string q = XmlDataService.XPathChuoi(id);
                if (_xml.Dem(B.TaiKhoan, $"MaNV={q}") > 0)
                    throw new LoiDuLieuException($"Không thể xóa: nhân viên {id} đang có tài khoản đăng nhập.");
                int n = _xml.Dem(B.PhieuNhap, $"MaNV={q}") + _xml.Dem(B.PhieuXuat, $"MaNV={q}");
                if (n > 0) throw new LoiDuLieuException($"Không thể xóa: nhân viên {id} đã lập {n} phiếu nhập/xuất.");
                _xml.Xoa(B.NhanVien, id);
                ThanhCong($"Đã xóa nhân viên {id}.");
            }
            catch (LoiDuLieuException ex) { BaoLoi(ex); }
            return RedirectToAction(nameof(Index));
        }
    }
}
