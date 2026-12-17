using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Controllers
{
    public class HangHoaController : BaseController
    {
        private readonly XmlDataService _xml;
        private readonly KhoService _kho;
        public HangHoaController(XmlDataService xml, KhoService kho) { _xml = xml; _kho = kho; }

        private void NapDanhSachLoai(string? chon = null) =>
            ViewBag.Loai = new SelectList(_xml.DocTatCa<LoaiHang>(B.LoaiHang), "MaLoai", "TenLoai", chon);

        public IActionResult Index(string? tuKhoa, string? maLoai, bool sapHet = false)
        {
            ViewBag.TuKhoa = tuKhoa; ViewBag.MaLoai = maLoai; ViewBag.SapHet = sapHet;
            NapDanhSachLoai(maLoai);
            return View(_kho.DanhSachHangHoa(tuKhoa, maLoai, sapHet));
        }

        public IActionResult Them()
        {
            ViewBag.LaSua = false; NapDanhSachLoai();
            return View("Form", new HangHoa { MaHang = _xml.TaoMaMoi(B.HangHoa), MucTonToiThieu = 5 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Them(HangHoa m)
        {
            ViewBag.LaSua = false; NapDanhSachLoai(m.MaLoai);
            if (!ModelState.IsValid) return View("Form", m);
            try
            {
                if (_xml.Dem(B.LoaiHang, $"MaLoai={XmlDataService.XPathChuoi(m.MaLoai)}") == 0)
                    throw new LoiDuLieuException("Loại hàng không tồn tại.");
                m.MaHang = _xml.TaoMaMoi(B.HangHoa);
                _xml.Them(B.HangHoa, m);
                ThanhCong($"Đã thêm hàng {m.MaHang} - {m.TenHang}.");
                return RedirectToAction(nameof(Index));
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View("Form", m); }
        }

        public IActionResult Sua(string id)
        {
            var m = _xml.TimTheoKhoa<HangHoa>(B.HangHoa, id);
            if (m == null) return NotFound();
            ViewBag.LaSua = true; NapDanhSachLoai(m.MaLoai);
            return View("Form", m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Sua(HangHoa m)
        {
            ViewBag.LaSua = true; NapDanhSachLoai(m.MaLoai);
            if (!ModelState.IsValid) return View("Form", m);
            try
            {
                var cu = _xml.TimTheoKhoa<HangHoa>(B.HangHoa, m.MaHang)
                         ?? throw new LoiDuLieuException("Không tìm thấy mặt hàng.");
                m.SoLuongTon = cu.SoLuongTon;   // tồn kho chỉ thay đổi qua phiếu nhập / xuất
                _xml.Sua(B.HangHoa, m);
                ThanhCong($"Đã cập nhật hàng {m.MaHang}.");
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
                int n = _xml.Dem(B.ChiTietPhieuNhap, $"MaHang={q}") + _xml.Dem(B.ChiTietPhieuXuat, $"MaHang={q}");
                if (n > 0) throw new LoiDuLieuException($"Không thể xóa: mặt hàng {id} đã có trong {n} dòng phiếu nhập/xuất.");
                _xml.Xoa(B.HangHoa, id);
                ThanhCong($"Đã xóa mặt hàng {id}.");
            }
            catch (LoiDuLieuException ex) { BaoLoi(ex); }
            return RedirectToAction(nameof(Index));
        }
    }
}
