using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Controllers
{
    public class NhaCungCapController : BaseController
    {
        private readonly XmlDataService _xml;
        public NhaCungCapController(XmlDataService xml) => _xml = xml;

        public IActionResult Index(string? tuKhoa)
        {
            ViewBag.TuKhoa = tuKhoa;
            return View(_xml.TimKiem<NhaCungCap>(B.NhaCungCap, tuKhoa, "MaNCC", "TenNCC", "DiaChi", "SoDienThoai", "Email"));
        }

        public IActionResult Them()
        {
            ViewBag.LaSua = false;
            return View("Form", new NhaCungCap { MaNCC = _xml.TaoMaMoi(B.NhaCungCap) });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Them(NhaCungCap m)
        {
            ViewBag.LaSua = false;
            if (!ModelState.IsValid) return View("Form", m);
            try
            {
                m.MaNCC = _xml.TaoMaMoi(B.NhaCungCap);
                _xml.Them(B.NhaCungCap, m);
                ThanhCong($"Đã thêm nhà cung cấp {m.MaNCC} - {m.TenNCC}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", m); }
        }

        public IActionResult Sua(string id)
        {
            var m = _xml.TimTheoKhoa<NhaCungCap>(B.NhaCungCap, id);
            if (m == null) return NotFound();
            ViewBag.LaSua = true;
            return View("Form", m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Sua(NhaCungCap m)
        {
            ViewBag.LaSua = true;
            if (!ModelState.IsValid) return View("Form", m);
            try
            {
                _xml.Sua(B.NhaCungCap, m);
                ThanhCong($"Đã cập nhật nhà cung cấp {m.MaNCC}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", m); }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Xoa(string id)
        {
            try
            {
                int soPhieu = _xml.Dem(B.PhieuNhap, $"MaNCC={XmlDataService.XPathChuoi(id)}");
                if (soPhieu > 0)
                    throw new LoiDuLieuException($"Không thể xóa: nhà cung cấp {id} đã có {soPhieu} phiếu nhập.");
                _xml.Xoa(B.NhaCungCap, id);
                ThanhCong($"Đã xóa nhà cung cấp {id}.");
            }
            catch (LoiDuLieuException ex) { BaoLoi(ex); }
            return RedirectToAction(nameof(Index));
        }
    }
}
