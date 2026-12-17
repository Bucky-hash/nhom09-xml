using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using QuanLyKhoHang.Models;

namespace QuanLyKhoHang.Services
{
    /// <summary>Lỗi nghiệp vụ / lỗi dữ liệu (trùng khóa, sai lược đồ XSD...) để hiển thị cho người dùng.</summary>
    public class LoiDuLieuException : Exception
    {
        public List<string> ChiTiet { get; }
        public LoiDuLieuException(string thongBao, IEnumerable<string>? chiTiet = null) : base(thongBao)
            => ChiTiet = chiTiet?.ToList() ?? new List<string>();
    }

    /// <summary>
    /// Lớp xử lý trung tâm của đồ án: đọc / thêm / sửa / xóa / tìm kiếm dữ liệu trên các file XML
    /// bằng DOM (XmlDocument) và XPath; kiểm tra hợp lệ theo lược đồ XSD trước mỗi lần ghi.
    /// </summary>
    public class XmlDataService
    {
        /// <summary>Khóa dùng chung để tránh 2 request cùng ghi đè một file XML.</summary>
        public static readonly object KhoaGhi = new();

        private const string XSI = "http://www.w3.org/2001/XMLSchema-instance";
        private readonly string _thuMucXml;
        private readonly string _thuMucXsd;
        private readonly ConcurrentDictionary<string, XmlSchemaSet> _boNhoSchema = new();

        public XmlDataService(IWebHostEnvironment env)
        {
            _thuMucXml = Path.Combine(env.ContentRootPath, "App_Data", "XML");
            _thuMucXsd = Path.Combine(env.ContentRootPath, "App_Data", "XSD");
            Directory.CreateDirectory(_thuMucXml);
        }

        public string DuongDanXml(Bang b) => Path.Combine(_thuMucXml, b.Ten + ".xml");
        public string DuongDanXsd(Bang b) => Path.Combine(_thuMucXsd, b.Ten + ".xsd");

        // =====================================================================
        //  MỞ FILE / TẠO FILE RỖNG
        // =====================================================================

        /// <summary>Nạp file XML vào cây DOM. Nếu file chưa có thì tạo cây rỗng chỉ có phần tử gốc.</summary>
        public XmlDocument Mo(Bang b)
        {
            var doc = new XmlDocument();
            string duongDan = DuongDanXml(b);
            if (File.Exists(duongDan))
                doc.Load(duongDan);
            else
                TaoGoc(doc, b);
            return doc;
        }

        /// <summary>Tạo phần tử gốc kèm thuộc tính xsi:noNamespaceSchemaLocation trỏ tới file XSD.</summary>
        public XmlElement TaoGoc(XmlDocument doc, Bang b)
        {
            doc.RemoveAll();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            XmlElement goc = doc.CreateElement(b.Goc);
            XmlAttribute attr = doc.CreateAttribute("xsi", "noNamespaceSchemaLocation", XSI);
            attr.Value = $"../XSD/{b.Ten}.xsd";
            goc.SetAttributeNode(attr);
            doc.AppendChild(goc);
            return goc;
        }

        // =====================================================================
        //  ĐỌC + TÌM KIẾM (XPath)
        // =====================================================================

        /// <summary>Đọc các bản ghi, có thể kèm điều kiện XPath. VD: DocTatCa(HangHoa, "MaLoai='LH01'")</summary>
        public List<Dictionary<string, string>> DocTatCa(Bang b, string? dieuKien = null)
        {
            var doc = Mo(b);
            string xpath = b.XPath + (string.IsNullOrWhiteSpace(dieuKien) ? "" : $"[{dieuKien}]");
            var ketQua = new List<Dictionary<string, string>>();
            foreach (XmlNode node in doc.SelectNodes(xpath)!)
                ketQua.Add(SangTuDien(node));
            return ketQua;
        }

        public List<T> DocTatCa<T>(Bang b, string? dieuKien = null) where T : new()
            => DocTatCa(b, dieuKien).Select(XmlMapper.SangDoiTuong<T>).ToList();

        public T? TimTheoKhoa<T>(Bang b, params string[] giaTriKhoa) where T : class, new()
        {
            var node = TimNode(Mo(b), b, giaTriKhoa);
            return node == null ? null : XmlMapper.SangDoiTuong<T>(SangTuDien(node));
        }

        /// <summary>Tìm kiếm gần đúng, không phân biệt hoa thường trên nhiều cột bằng hàm XPath contains() + translate().</summary>
        public List<T> TimKiem<T>(Bang b, string? tuKhoa, params string[] cacCot) where T : new()
        {
            if (string.IsNullOrWhiteSpace(tuKhoa)) return DocTatCa<T>(b);
            string tk = XPathChuoi(tuKhoa.Trim().ToLower(new CultureInfo("vi-VN")));
            string dieuKien = string.Join(" or ", cacCot.Select(c =>
                $"contains(translate({c}, '{TiengViet.HOA}', '{TiengViet.THUONG}'), {tk})"));
            return DocTatCa<T>(b, dieuKien);
        }

        /// <summary>Đếm số bản ghi thỏa điều kiện - dùng kiểm tra ràng buộc khóa ngoại trước khi xóa.</summary>
        public int Dem(Bang b, string dieuKien) => Mo(b).SelectNodes($"{b.XPath}[{dieuKien}]")!.Count;

        public XmlElement? TimNode(XmlDocument doc, Bang b, params string[] giaTriKhoa)
            => doc.SelectSingleNode($"{b.XPath}[{DieuKienKhoa(b, giaTriKhoa)}]") as XmlElement;

        public static string DieuKienKhoa(Bang b, string[] giaTri)
        {
            if (giaTri.Length != b.Khoa.Length)
                throw new ArgumentException($"Bảng {b.Ten} cần {b.Khoa.Length} giá trị khóa");
            return string.Join(" and ", b.Khoa.Select((k, i) => $"{k}={XPathChuoi(giaTri[i])}"));
        }

        /// <summary>Đặt chuỗi vào biểu thức XPath an toàn (tránh lỗi khi chuỗi có dấu nháy).</summary>
        public static string XPathChuoi(string s)
        {
            if (!s.Contains('\'')) return $"'{s}'";
            if (!s.Contains('"')) return $"\"{s}\"";
            return "concat('" + s.Replace("'", "', \"'\", '") + "')";
        }

        public static Dictionary<string, string> SangTuDien(XmlNode node)
        {
            var d = new Dictionary<string, string>();
            foreach (XmlNode con in node.ChildNodes)
                if (con.NodeType == XmlNodeType.Element) d[con.Name] = con.InnerText;
            return d;
        }

        // =====================================================================
        //  THÊM / SỬA / XÓA (DOM)
        // =====================================================================

        public void Them(Bang b, object doiTuong) => Them(b, XmlMapper.SangTuDien(doiTuong));

        public void Them(Bang b, IDictionary<string, string?> duLieu)
        {
            lock (KhoaGhi)
            {
                var doc = Mo(b);
                var khoa = LayGiaTriKhoa(b, duLieu);
                if (TimNode(doc, b, khoa) != null)
                    throw new LoiDuLieuException($"{b.TieuDe} có mã '{string.Join(", ", khoa)}' đã tồn tại.");
                doc.DocumentElement!.AppendChild(TaoPhanTu(doc, b, duLieu));
                Luu(b, doc);
            }
        }

        public void Sua(Bang b, object doiTuong) => Sua(b, XmlMapper.SangTuDien(doiTuong));

        public void Sua(Bang b, IDictionary<string, string?> duLieu)
        {
            lock (KhoaGhi)
            {
                var doc = Mo(b);
                var khoa = LayGiaTriKhoa(b, duLieu);
                XmlElement nodeCu = TimNode(doc, b, khoa)
                    ?? throw new LoiDuLieuException($"Không tìm thấy {b.TieuDe.ToLower()} có mã '{string.Join(", ", khoa)}'.");
                doc.DocumentElement!.ReplaceChild(TaoPhanTu(doc, b, duLieu), nodeCu);
                Luu(b, doc);
            }
        }

        public void Xoa(Bang b, params string[] giaTriKhoa)
        {
            lock (KhoaGhi)
            {
                var doc = Mo(b);
                XmlElement node = TimNode(doc, b, giaTriKhoa)
                    ?? throw new LoiDuLieuException($"Không tìm thấy {b.TieuDe.ToLower()} cần xóa.");
                doc.DocumentElement!.RemoveChild(node);
                Luu(b, doc);
            }
        }

        /// <summary>Tạo phần tử bản ghi, các phần tử con theo đúng thứ tự cột trong XSD; bỏ qua cột rỗng (minOccurs=0).</summary>
        public XmlElement TaoPhanTu(XmlDocument doc, Bang b, IDictionary<string, string?> duLieu)
        {
            XmlElement banGhi = doc.CreateElement(b.Ten);
            foreach (var cot in b.Cot)
            {
                if (!duLieu.TryGetValue(cot.Ten, out var giaTri) || string.IsNullOrWhiteSpace(giaTri)) continue;
                XmlElement e = doc.CreateElement(cot.Ten);
                e.InnerText = giaTri.Trim();
                banGhi.AppendChild(e);
            }
            return banGhi;
        }

        private static string[] LayGiaTriKhoa(Bang b, IDictionary<string, string?> duLieu)
            => b.Khoa.Select(k => duLieu.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v)
                    ? v.Trim() : throw new LoiDuLieuException($"Thiếu giá trị khóa {k}.")).ToArray();

        /// <summary>Sinh mã tự động: lấy phần số lớn nhất + 1. VD HH015 → HH016</summary>
        public string TaoMaMoi(Bang b) => TaoMaMoi(b, Mo(b));

        public string TaoMaMoi(Bang b, XmlDocument doc)
        {
            if (b.TienToMa == null) throw new InvalidOperationException($"Bảng {b.Ten} không tự sinh mã.");
            int max = 0;
            foreach (XmlNode n in doc.SelectNodes($"{b.XPath}/{b.Khoa[0]}")!)
            {
                string so = n.InnerText.Trim().Substring(Math.Min(b.TienToMa.Length, n.InnerText.Trim().Length));
                if (int.TryParse(so, out int x) && x > max) max = x;
            }
            return b.TienToMa + (max + 1).ToString().PadLeft(b.DoDaiSo, '0');
        }

        // =====================================================================
        //  KIỂM TRA HỢP LỆ THEO XSD + LƯU FILE
        // =====================================================================

        public XmlSchemaSet LaySchema(Bang b) => _boNhoSchema.GetOrAdd(b.Ten, _ =>
        {
            var set = new XmlSchemaSet();
            set.Add(null, DuongDanXsd(b));
            set.Compile();
            return set;
        });

        /// <summary>Kiểm tra cây DOM (trong bộ nhớ) theo XSD, trả về danh sách lỗi (rỗng = hợp lệ).</summary>
        public List<string> KiemTraHopLe(Bang b, XmlDocument doc)
        {
            var loi = new List<string>();
            doc.Schemas = LaySchema(b);
            doc.Validate((_, e) => loi.Add(DichLoi(e.Message)));
            return loi;
        }

        /// <summary>Kiểm tra file XML trên đĩa: đúng cú pháp (well-formed) và hợp lệ (valid) theo XSD, có số dòng.</summary>
        public List<string> KiemTraFile(Bang b)
        {
            var loi = new List<string>();
            string duongDan = DuongDanXml(b);
            if (!File.Exists(duongDan)) { loi.Add("Không tìm thấy file " + b.Ten + ".xml"); return loi; }

            var caiDat = new XmlReaderSettings { ValidationType = ValidationType.Schema };
            caiDat.Schemas.Add(LaySchema(b));
            caiDat.ValidationEventHandler += (_, e) =>
                loi.Add($"Dòng {e.Exception.LineNumber}, cột {e.Exception.LinePosition}: {DichLoi(e.Message)}");
            try
            {
                using var reader = XmlReader.Create(duongDan, caiDat);
                while (reader.Read()) { }
            }
            catch (XmlException ex)
            {
                loi.Add($"Lỗi cú pháp XML (dòng {ex.LineNumber}): {ex.Message}");
            }
            return loi;
        }

        /// <summary>Ghi cây DOM xuống file sau khi đã kiểm tra hợp lệ theo XSD.</summary>
        public void Luu(Bang b, XmlDocument doc)
        {
            var loi = KiemTraHopLe(b, doc);
            if (loi.Count > 0)
                throw new LoiDuLieuException($"Dữ liệu không hợp lệ theo lược đồ {b.Ten}.xsd nên chưa được lưu.", loi);

            var caiDat = new XmlWriterSettings { Indent = true, IndentChars = "  ", Encoding = new UTF8Encoding(false) };
            lock (KhoaGhi)
            {
                using var writer = XmlWriter.Create(DuongDanXml(b), caiDat);
                doc.Save(writer);
            }
        }

        /// <summary>Chuyển một số thông báo lỗi XSD phổ biến sang tiếng Việt cho dễ hiểu.</summary>
        private static string DichLoi(string thongBao)
        {
            if (thongBao.Contains("Pattern constraint failed")) return "Sai định dạng (không khớp mẫu pattern trong XSD) – " + thongBao;
            if (thongBao.Contains("duplicate key", StringComparison.OrdinalIgnoreCase)) return "Trùng khóa chính (vi phạm xs:key) – " + thongBao;
            if (thongBao.Contains("invalid child element")) return "Sai cấu trúc phần tử – " + thongBao;
            if (thongBao.Contains("Enumeration constraint failed")) return "Giá trị không nằm trong danh sách cho phép – " + thongBao;
            if (thongBao.Contains("MinInclusive")) return "Giá trị nhỏ hơn mức cho phép – " + thongBao;
            return thongBao;
        }
    }

    public static class TiengViet
    {
        public const string HOA = "ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ";
        public const string THUONG = "abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ";
    }
}
