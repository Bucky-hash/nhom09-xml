using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TaiKhoanController : BaseController
    {
        private readonly XmlDataService _xml;
        public TaiKhoanController(XmlDataService xml) => _xml = xml;

        private void NapNhanVien(string? chon, bool laSua)
        {
            var nv = _xml.DocTatCa<NhanVien>(B.NhanVien);
            var daCo = _xml.DocTatCa<TaiKhoan>(B.TaiKhoan).Select(t => t.MaNV).ToHashSet();
            // khi thêm mới chỉ cho chọn nhân viên chưa có tài khoản
            var ds = nv.Where(n => laSua || !daCo.Contains(n.MaNV))
                       .Select(n => new { n.MaNV, Ten = $"{n.MaNV} - {n.HoTen}" });
            ViewBag.NhanVien = new SelectList(ds, "MaNV", "Ten", chon);
        }

        public IActionResult Index()
        {
            var nv = _xml.DocTatCa<NhanVien>(B.NhanVien).ToDictionary(n => n.MaNV, n => n.HoTen);
            var ds = _xml.DocTatCa<TaiKhoan>(B.TaiKhoan);
            ds.ForEach(t => t.HoTen = nv.GetValueOrDefault(t.MaNV, "?"));
            return View(ds);
        }

        public IActionResult Them()
        {
            NapNhanVien(null, false);
            return View("Form", new TaiKhoanFormVM());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Them(TaiKhoanFormVM vm)
        {
            NapNhanVien(vm.TaiKhoan.MaNV, false);
            if (string.IsNullOrWhiteSpace(vm.MatKhau))
                ModelState.AddModelError(nameof(vm.MatKhau), "Vui lòng nhập mật khẩu");
            if (!ModelState.IsValid) return View("Form", vm);
            try
            {
                if (_xml.Dem(B.TaiKhoan, $"MaNV={XmlDataService.XPathChuoi(vm.TaiKhoan.MaNV)}") > 0)
                    throw new LoiDuLieuException("Nhân viên này đã có tài khoản.");
                vm.TaiKhoan.MatKhau = TaiKhoanService.MaHoa(vm.MatKhau!);
                _xml.Them(B.TaiKhoan, vm.TaiKhoan);
                ThanhCong($"Đã tạo tài khoản {vm.TaiKhoan.TenDangNhap}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", vm); }
        }

        public IActionResult Sua(string id)
        {
            var tk = _xml.TimTheoKhoa<TaiKhoan>(B.TaiKhoan, id);
            if (tk == null) return NotFound();
            NapNhanVien(tk.MaNV, true);
            return View("Form", new TaiKhoanFormVM { LaSua = true, TaiKhoan = tk });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Sua(TaiKhoanFormVM vm)
        {
            vm.LaSua = true;
            NapNhanVien(vm.TaiKhoan.MaNV, true);
            if (!ModelState.IsValid) return View("Form", vm);
            try
            {
                var cu = _xml.TimTheoKhoa<TaiKhoan>(B.TaiKhoan, vm.TaiKhoan.TenDangNhap)
                         ?? throw new LoiDuLieuException("Không tìm thấy tài khoản.");
                if (cu.TenDangNhap == User.Identity!.Name && vm.TaiKhoan.Quyen != "Admin")
                    throw new LoiDuLieuException("Không thể tự hạ quyền tài khoản đang đăng nhập.");
                cu.Quyen = vm.TaiKhoan.Quyen;
                cu.MaNV = vm.TaiKhoan.MaNV;
                if (!string.IsNullOrWhiteSpace(vm.MatKhau)) cu.MatKhau = TaiKhoanService.MaHoa(vm.MatKhau);
                _xml.Sua(B.TaiKhoan, cu);
                ThanhCong($"Đã cập nhật tài khoản {cu.TenDangNhap}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", vm); }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Xoa(string id)
        {
            try
            {
                if (id == User.Identity!.Name)
                    throw new LoiDuLieuException("Không thể xóa tài khoản đang đăng nhập.");
                _xml.Xoa(B.TaiKhoan, id);
                ThanhCong($"Đã xóa tài khoản {id}.");
            }
            catch (LoiDuLieuException ex) { BaoLoi(ex); }
            return RedirectToAction(nameof(Index));
        }
    }
}
