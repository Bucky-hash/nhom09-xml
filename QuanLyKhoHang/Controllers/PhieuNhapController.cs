using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Controllers
{
    public class PhieuNhapController : BaseController
    {
        private readonly XmlDataService _xml;
        private readonly KhoService _kho;
        public PhieuNhapController(XmlDataService xml, KhoService kho) { _xml = xml; _kho = kho; }

        private void NapDuLieuForm(string? maNCC = null)
        {
            ViewBag.NhaCungCap = new SelectList(_xml.DocTatCa<NhaCungCap>(B.NhaCungCap), "MaNCC", "TenNCC", maNCC);
            ViewBag.HangHoa = _kho.DanhSachHangHoa();
        }

        public IActionResult Index(DateTime? tuNgay, DateTime? denNgay, string? maNCC)
        {
            ViewBag.TuNgay = tuNgay; ViewBag.DenNgay = denNgay; ViewBag.MaNCC = maNCC;
            ViewBag.NhaCungCap = new SelectList(_xml.DocTatCa<NhaCungCap>(B.NhaCungCap), "MaNCC", "TenNCC", maNCC);
            return View(_kho.DanhSachPhieuNhap(tuNgay, denNgay, maNCC));
        }

        public IActionResult ChiTiet(string id)
        {
            var p = _kho.LayPhieuNhap(id);
            return p == null ? NotFound() : View(p);
        }

        public IActionResult Tao()
        {
            NapDuLieuForm();
            return View(new PhieuNhapFormVM());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Tao(PhieuNhapFormVM vm)
        {
            NapDuLieuForm(vm.MaNCC);
            if (!ModelState.IsValid) return View(vm);
            try
            {
                string ma = _kho.TaoPhieuNhap(vm, MaNV);
                ThanhCong($"Đã lập phiếu nhập {ma}, số lượng tồn đã được cộng vào kho.");
                return RedirectToAction(nameof(ChiTiet), new { id = ma });
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View(vm); }
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public IActionResult Xoa(string id)
        {
            try
            {
                _kho.XoaPhieuNhap(id);
                ThanhCong($"Đã hủy phiếu nhập {id} và trừ lại số lượng tồn.");
            }
            catch (LoiDuLieuException ex) { BaoLoi(ex); }
            return RedirectToAction(nameof(Index));
        }
    }
}
