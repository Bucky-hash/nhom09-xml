using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;

namespace QuanLyKhoHang.Controllers
{
    /// <summary>Chức năng hệ thống: kiểm tra hợp lệ XML/XSD, chuyển dữ liệu Database ⇄ XML, xem mã nguồn file.</summary>
    [Authorize(Roles = "Admin")]
    public class HeThongController : BaseController
    {
        private readonly XmlDataService _xml;
        private readonly DatabaseService _db;
        private readonly XsltService _xslt;

        public HeThongController(XmlDataService xml, DatabaseService db, XsltService xslt)
        {
            _xml = xml; _db = db; _xslt = xslt;
        }

        private HeThongVM TaoVM()
        {
            var vm = new HeThongVM { ChuoiKetNoi = _db.ChuoiKetNoi };
            foreach (var b in DanhMucBang.TatCa)
            {
                var f = new FileInfo(_xml.DuongDanXml(b));
                var tt = new TrangThaiFile { Bang = b, TonTai = f.Exists };
                if (f.Exists)
                {
                    tt.KichThuoc = f.Length;
                    tt.SuaLuc = f.LastWriteTime;
                    tt.Loi = _xml.KiemTraFile(b);
                    try { tt.SoBanGhi = _xml.Mo(b).SelectNodes(b.XPath)!.Count; } catch { tt.SoBanGhi = 0; }
                }
                else tt.Loi.Add("Chưa có file");
                vm.CacFile.Add(tt);
            }
            return vm;
        }

        public IActionResult Index() => View(TaoVM());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult KiemTraKetNoi()
        {
            var vm = TaoVM();
            try
            {
                vm.SoDongCsdl = _db.KiemTraKetNoi();
                vm.KetNoiDuoc = true;
            }
            catch (Exception ex) { vm.KetNoiDuoc = false; vm.LoiKetNoi = ex.Message; }
            return View("Index", vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult TaoXml()
        {
            try
            {
                var kq = _db.TaoXmlTuCsdl();
                var vm = TaoVM();
                vm.TieuDeKetQua = "Đã tạo lại các file XML từ CSDL SQL Server (SELECT ... FOR XML PATH)";
                vm.KetQua = kq;
                return View("Index", vm);
            }
            catch (LoiDuLieuException ex) { var vm = TaoVM(); vm.TieuDeKetQua = ex.Message; vm.ChiTietLoi = ex.ChiTiet; return View("Index", vm); }
            catch (Exception ex) { var vm = TaoVM(); vm.TieuDeKetQua = "Không thể tạo XML từ CSDL"; vm.ChiTietLoi.Add(ex.Message); return View("Index", vm); }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CapNhatCsdl()
        {
            try
            {
                var kq = _db.CapNhatCsdlTuXml();
                var vm = TaoVM();
                vm.TieuDeKetQua = "Đã cập nhật CSDL SQL Server từ các file XML (xml.nodes / xml.value)";
                vm.KetQua = kq;
                return View("Index", vm);
            }
            catch (LoiDuLieuException ex) { var vm = TaoVM(); vm.TieuDeKetQua = ex.Message; vm.ChiTietLoi = ex.ChiTiet; return View("Index", vm); }
            catch (Exception ex) { var vm = TaoVM(); vm.TieuDeKetQua = "Không thể cập nhật CSDL"; vm.ChiTietLoi.Add(ex.Message); return View("Index", vm); }
        }

        /// <summary>Xem nội dung file XML / XSD / XSLT ngay trên trình duyệt.</summary>
        public IActionResult XemFile(string id, string loai = "xml")
        {
            string? duongDan = loai switch
            {
                "xml" => DanhMucBang.Lay(id) is { } b ? _xml.DuongDanXml(b) : null,
                "xsd" => DanhMucBang.Lay(id) is { } b2 ? _xml.DuongDanXsd(b2) : null,
                "xslt" => Path.GetFileName(id) == id ? _xslt.DuongDan(id) : null,
                _ => null
            };
            if (duongDan == null || !System.IO.File.Exists(duongDan)) return NotFound();
            ViewBag.TenFile = Path.GetFileName(duongDan);
            ViewBag.Loai = loai;
            ViewBag.NoiDung = System.IO.File.ReadAllText(duongDan);
            ViewBag.CacXslt = Directory.GetFiles(Path.GetDirectoryName(_xslt.DuongDan("x"))!, "*.xslt")
                                       .Select(Path.GetFileNameWithoutExtension).OrderBy(x => x).ToList();
            return View();
        }

        public IActionResult TaiFile(string id, string loai = "xml")
        {
            var b = DanhMucBang.Lay(id);
            if (b == null) return NotFound();
            string duongDan = loai == "xsd" ? _xml.DuongDanXsd(b) : _xml.DuongDanXml(b);
            return PhysicalFile(duongDan, "application/xml", Path.GetFileName(duongDan));
        }
    }
}
