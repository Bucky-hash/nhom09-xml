using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;

namespace QuanLyKhoHang.Controllers
{
    public class PhieuXuatController : BaseController
    {
        private readonly KhoService _kho;
        public PhieuXuatController(KhoService kho) => _kho = kho;

        public IActionResult Index(DateTime? tuNgay, DateTime? denNgay, string? tuKhoa)
        {
            ViewBag.TuNgay = tuNgay; ViewBag.DenNgay = denNgay; ViewBag.TuKhoa = tuKhoa;
            return View(_kho.DanhSachPhieuXuat(tuNgay, denNgay, tuKhoa));
        }

        public IActionResult ChiTiet(string id)
        {
            var p = _kho.LayPhieuXuat(id);
            return p == null ? NotFound() : View(p);
        }

        public IActionResult Tao()
        {
            ViewBag.HangHoa = _kho.DanhSachHangHoa();
            return View(new PhieuXuatFormVM());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Tao(PhieuXuatFormVM vm)
        {
            ViewBag.HangHoa = _kho.DanhSachHangHoa();
            if (!ModelState.IsValid) return View(vm);
            try
            {
                string ma = _kho.TaoPhieuXuat(vm, MaNV);
                ThanhCong($"Đã lập phiếu xuất {ma}, số lượng tồn đã được trừ khỏi kho.");
                return RedirectToAction(nameof(ChiTiet), new { id = ma });
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View(vm); }
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public IActionResult Xoa(string id)
        {
            try
            {
                _kho.XoaPhieuXuat(id);
                ThanhCong($"Đã hủy phiếu xuất {id} và hoàn lại số lượng vào kho.");
            }
            catch (LoiDuLieuException ex) { BaoLoi(ex); }
            return RedirectToAction(nameof(Index));
        }
    }
}
