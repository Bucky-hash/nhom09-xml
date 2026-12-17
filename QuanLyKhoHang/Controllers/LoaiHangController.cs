using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Controllers
{
    public class LoaiHangController : BaseController
    {
        private readonly XmlDataService _xml;
        public LoaiHangController(XmlDataService xml) => _xml = xml;

        public IActionResult Index(string? tuKhoa)
        {
            var ds = _xml.TimKiem<LoaiHang>(B.LoaiHang, tuKhoa, "MaLoai", "TenLoai", "MoTa");
            var hang = _xml.DocTatCa<HangHoa>(B.HangHoa);
            ds.ForEach(l => l.SoMatHang = hang.Count(h => h.MaLoai == l.MaLoai));
            ViewBag.TuKhoa = tuKhoa;
            return View(ds);
        }

        public IActionResult Them()
        {
            ViewBag.LaSua = false;
            return View("Form", new LoaiHang { MaLoai = _xml.TaoMaMoi(B.LoaiHang) });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Them(LoaiHang m)
        {
            ViewBag.LaSua = false;
            if (!ModelState.IsValid) return View("Form", m);
            try
            {
                m.MaLoai = _xml.TaoMaMoi(B.LoaiHang);
                _xml.Them(B.LoaiHang, m);
                ThanhCong($"Đã thêm loại hàng {m.MaLoai} - {m.TenLoai}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", m); }
        }

        public IActionResult Sua(string id)
        {
            var m = _xml.TimTheoKhoa<LoaiHang>(B.LoaiHang, id);
            if (m == null) return NotFound();
            ViewBag.LaSua = true;
            return View("Form", m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Sua(LoaiHang m)
        {
            ViewBag.LaSua = true;
            if (!ModelState.IsValid) return View("Form", m);
            try
            {
                _xml.Sua(B.LoaiHang, m);
                ThanhCong($"Đã cập nhật loại hàng {m.MaLoai}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", m); }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Xoa(string id)
        {
            try
            {
                int soHang = _xml.Dem(B.HangHoa, $"MaLoai={XmlDataService.XPathChuoi(id)}");
                if (soHang > 0)
                    throw new LoiDuLieuException($"Không thể xóa: còn {soHang} mặt hàng thuộc loại {id}.");
                _xml.Xoa(B.LoaiHang, id);
                ThanhCong($"Đã xóa loại hàng {id}.");
            }
            catch (LoiDuLieuException ex) { BaoLoi(ex); }
            return RedirectToAction(nameof(Index));
        }
    }
}
