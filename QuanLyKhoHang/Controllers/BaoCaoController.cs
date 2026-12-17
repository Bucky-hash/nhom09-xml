using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Controllers
{
    /// <summary>Hiển thị dữ liệu XML lên trình duyệt thông qua các file XSLT (biến đổi phía server).</summary>
    public class BaoCaoController : BaseController
    {
        private readonly XsltService _xslt;
        private readonly XmlDataService _xml;
        public BaoCaoController(XsltService xslt, XmlDataService xml) { _xslt = xslt; _xml = xml; }

        private static string ThuongHoa(string? s) => (s ?? "").Trim().ToLower(new CultureInfo("vi-VN"));

        private ContentResult Html(string tenXslt, Bang[] cacBang, Dictionary<string, string?> thamSo)
            => Content(_xslt.BienDoi(tenXslt, cacBang, thamSo, HoTen), "text/html; charset=utf-8");

        public IActionResult Index()
        {
            ViewBag.Loai = new SelectList(_xml.DocTatCa<LoaiHang>(B.LoaiHang), "MaLoai", "TenLoai");
            ViewBag.PhieuNhap = _xml.DocTatCa<PhieuNhap>(B.PhieuNhap).OrderByDescending(p => p.MaPN).ToList();
            ViewBag.PhieuXuat = _xml.DocTatCa<PhieuXuat>(B.PhieuXuat).OrderByDescending(p => p.MaPX).ToList();
            return View();
        }

        /// <summary>Báo cáo tồn kho - BaoCaoTonKho.xslt (tham số: tuKhoa, maLoai, sapHet)</summary>
        public IActionResult TonKho(string? tuKhoa, string? maLoai, bool sapHet = false) =>
            Html("BaoCaoTonKho", new[] { B.HangHoa, B.LoaiHang }, new()
            {
                ["tuKhoa"] = ThuongHoa(tuKhoa),
                ["maLoai"] = maLoai,
                ["sapHet"] = sapHet ? "1" : ""
            });

        /// <summary>Thống kê nhập - xuất - tồn theo khoảng thời gian - ThongKeNhapXuat.xslt</summary>
        public IActionResult NhapXuat(DateTime? tuNgay, DateTime? denNgay) =>
            Html("ThongKeNhapXuat",
                new[] { B.HangHoa, B.PhieuNhap, B.ChiTietPhieuNhap, B.PhieuXuat, B.ChiTietPhieuXuat }, new()
                {
                    ["tuNgay"] = tuNgay?.ToString("yyyyMMdd") ?? "0",
                    ["denNgay"] = denNgay?.ToString("yyyyMMdd") ?? "99999999",
                    ["moTaKy"] = (tuNgay, denNgay) switch
                    {
                        (null, null) => "Toàn bộ thời gian",
                        _ => $"Từ {tuNgay?.ToString("dd/MM/yyyy") ?? "..."} đến {denNgay?.ToString("dd/MM/yyyy") ?? "..."}"
                    }
                });

        /// <summary>In phiếu nhập - InPhieuNhap.xslt (tham số maPN)</summary>
        public IActionResult PhieuNhap(string id) =>
            Html("InPhieuNhap", new[] { B.PhieuNhap, B.ChiTietPhieuNhap, B.HangHoa, B.NhaCungCap, B.NhanVien },
                new() { ["maPN"] = id });

        /// <summary>In phiếu xuất - InPhieuXuat.xslt (tham số maPX)</summary>
        public IActionResult PhieuXuat(string id) =>
            Html("InPhieuXuat", new[] { B.PhieuXuat, B.ChiTietPhieuXuat, B.HangHoa, B.NhanVien },
                new() { ["maPX"] = id });

        /// <summary>Danh sách nhà cung cấp - DanhSachNhaCungCap.xslt</summary>
        public IActionResult NhaCungCap(string? tuKhoa) =>
            Html("DanhSachNhaCungCap", new[] { B.NhaCungCap, B.PhieuNhap, B.ChiTietPhieuNhap },
                new() { ["tuKhoa"] = ThuongHoa(tuKhoa) });

        /// <summary>Danh sách nhân viên - DanhSachNhanVien.xslt</summary>
        [Authorize(Roles = "Admin")]
        public IActionResult NhanVien(string? tuKhoa) =>
            Html("DanhSachNhanVien", new[] { B.NhanVien, B.TaiKhoan, B.PhieuNhap, B.PhieuXuat },
                new() { ["tuKhoa"] = ThuongHoa(tuKhoa) });
    }
}
