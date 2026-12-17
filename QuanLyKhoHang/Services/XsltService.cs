using System.Collections.Concurrent;
using System.Xml;
using System.Xml.Xsl;
using QuanLyKhoHang.Models;

namespace QuanLyKhoHang.Services
{
    /// <summary>
    /// Biến đổi dữ liệu XML thành trang HTML bằng XSLT (XslCompiledTransform) để hiển thị lên trình duyệt.
    /// Dữ liệu đầu vào được ghép từ nhiều file XML thành một tài liệu:
    ///   &lt;DuLieu NgayIn=".." NguoiIn=".."&gt; &lt;DanhSachHangHoa&gt;...&lt;/DanhSachHangHoa&gt; &lt;DanhSachLoaiHang&gt;... &lt;/DuLieu&gt;
    /// </summary>
    public class XsltService
    {
        private readonly XmlDataService _xml;
        private readonly string _thuMucXslt;
        private readonly ConcurrentDictionary<string, XslCompiledTransform> _boNho = new();
        private readonly bool _laDev;

        public XsltService(XmlDataService xml, IWebHostEnvironment env)
        {
            _xml = xml;
            _thuMucXslt = Path.Combine(env.ContentRootPath, "App_Data", "XSLT");
            _laDev = env.IsDevelopment();
        }

        public string DuongDan(string tenXslt) => Path.Combine(_thuMucXslt, tenXslt + ".xslt");

        /// <summary>Ghép các file XML cần dùng thành 1 tài liệu nguồn cho XSLT.</summary>
        public XmlDocument GhepDuLieu(IEnumerable<Bang> cacBang, string nguoiIn)
        {
            var nguon = new XmlDocument();
            XmlElement goc = nguon.CreateElement("DuLieu");
            goc.SetAttribute("NgayIn", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
            goc.SetAttribute("NguoiIn", nguoiIn);
            nguon.AppendChild(goc);
            foreach (var b in cacBang)
                goc.AppendChild(nguon.ImportNode(_xml.Mo(b).DocumentElement!, true));
            return nguon;
        }

        /// <summary>Nạp + biên dịch file XSLT (có dùng xsl:include nên cần XmlUrlResolver).</summary>
        private XslCompiledTransform LayXslt(string tenXslt)
        {
            XslCompiledTransform TaiMoi()
            {
                var xslt = new XslCompiledTransform();
                xslt.Load(DuongDan(tenXslt), XsltSettings.Default, new XmlUrlResolver());
                return xslt;
            }
            // Khi đang phát triển thì luôn nạp lại để sửa file .xslt là thấy ngay
            return _laDev ? TaiMoi() : _boNho.GetOrAdd(tenXslt, _ => TaiMoi());
        }

        /// <summary>Thực hiện biến đổi và trả về chuỗi HTML.</summary>
        public string BienDoi(string tenXslt, IEnumerable<Bang> cacBang, IDictionary<string, string?> thamSo, string nguoiIn)
        {
            var xslt = LayXslt(tenXslt);
            var args = new XsltArgumentList();
            foreach (var (ten, giaTri) in thamSo)
                args.AddParam(ten, "", giaTri ?? "");

            using var sw = new StringWriter();
            using (var writer = XmlWriter.Create(sw, xslt.OutputSettings))
                xslt.Transform(GhepDuLieu(cacBang, nguoiIn), args, writer);
            return sw.ToString();
        }
    }
}
