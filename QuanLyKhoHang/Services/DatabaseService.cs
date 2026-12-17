using System.Data;
using System.Data.Common;
using System.Xml;
using QuanLyKhoHang.Models;

namespace QuanLyKhoHang.Services
{
    public class KetQuaBang
    {
        public string Bang { get; set; } = "";
        public int SoBanGhi { get; set; }
        public bool ThanhCong { get; set; } = true;
        public string? GhiChu { get; set; }
    }

    /// <summary>
    /// Đồng bộ dữ liệu giữa CSDL SQL Server và các file XML:
    ///  - Database → XML : dùng SELECT ... FOR XML PATH, ROOT (SQL Server tự sinh XML)
    ///  - XML → Database : dùng kiểu dữ liệu xml, phương thức nodes() và value() của SQL Server
    /// </summary>
    public class DatabaseService
    {
        private readonly string _chuoiKetNoi;
        private readonly XmlDataService _xml;

        public DatabaseService(IConfiguration config, XmlDataService xml)
        {
            _chuoiKetNoi = config.GetConnectionString("QuanLyKho") ?? "";
            _xml = xml;
        }

        public string ChuoiKetNoi => _chuoiKetNoi;

        private DbConnection TaoKetNoi()
        {
#if KHONG_SQL
            throw new InvalidOperationException("Bản build này không kèm thư viện Microsoft.Data.SqlClient (build với -p:KhongSql=true).");
#else
            return new Microsoft.Data.SqlClient.SqlConnection(_chuoiKetNoi);
#endif
        }

        /// <summary>Thử kết nối và đếm số dòng mỗi bảng trong CSDL.</summary>
        public List<KetQuaBang> KiemTraKetNoi()
        {
            var kq = new List<KetQuaBang>();
            using var con = TaoKetNoi();
            con.Open();
            foreach (var b in DanhMucBang.TatCa)
            {
                using var cmd = con.CreateCommand();
                cmd.CommandText = $"SELECT COUNT(*) FROM {b.Ten}";
                kq.Add(new KetQuaBang { Bang = b.Ten, SoBanGhi = Convert.ToInt32(cmd.ExecuteScalar()) });
            }
            return kq;
        }

        // =====================================================================
        //  1) CSDL  →  XML
        // =====================================================================

        /// <summary>Tạo câu lệnh FOR XML, ví dụ:
        /// SELECT (SELECT MaHang, TenHang, ... FROM HangHoa ORDER BY MaHang
        ///         FOR XML PATH('HangHoa'), ROOT('DanhSachHangHoa'), TYPE)</summary>
        public static string CauLenhForXml(Bang b) =>
            $"SELECT (SELECT {string.Join(", ", b.Cot.Select(c => c.Ten))} FROM {b.Ten} " +
            $"ORDER BY {string.Join(", ", b.Khoa)} " +
            $"FOR XML PATH('{b.Ten}'), ROOT('{b.Goc}'), TYPE)";

        public List<KetQuaBang> TaoXmlTuCsdl()
        {
            var danhSach = new List<(Bang bang, XmlDocument doc)>();
            using (var con = TaoKetNoi())
            {
                con.Open();
                foreach (var b in DanhMucBang.TatCa)
                {
                    using var cmd = con.CreateCommand();
                    cmd.CommandText = CauLenhForXml(b);
                    object? ketQua = cmd.ExecuteScalar();

                    var doc = new XmlDocument();
                    XmlElement gocMoi = _xml.TaoGoc(doc, b);       // gốc có xsi:noNamespaceSchemaLocation
                    if (ketQua is string chuoiXml && chuoiXml.Length > 0)
                    {
                        var tam = new XmlDocument();
                        tam.LoadXml(chuoiXml);
                        foreach (XmlNode n in tam.DocumentElement!.ChildNodes)
                            gocMoi.AppendChild(doc.ImportNode(n, true));
                    }
                    danhSach.Add((b, doc));
                }
            }

            // Kiểm tra hợp lệ toàn bộ trước, chỉ ghi file khi tất cả đều hợp lệ
            var loi = danhSach.SelectMany(x => _xml.KiemTraHopLe(x.bang, x.doc).Select(e => $"{x.bang.Ten}: {e}")).ToList();
            if (loi.Count > 0)
                throw new LoiDuLieuException("Dữ liệu lấy từ CSDL không hợp lệ theo XSD, chưa ghi đè file XML.", loi);

            var kq = new List<KetQuaBang>();
            foreach (var (b, doc) in danhSach)
            {
                _xml.Luu(b, doc);
                kq.Add(new KetQuaBang { Bang = b.Ten, SoBanGhi = doc.SelectNodes(b.XPath)!.Count, GhiChu = b.Ten + ".xml" });
            }
            return kq;
        }

        // =====================================================================
        //  2) XML  →  CSDL
        // =====================================================================

        /// <summary>Tạo câu lệnh đọc XML bằng nodes()/value(), ví dụ:
        /// DECLARE @x XML = CAST(@DuLieu AS XML);
        /// INSERT INTO HangHoa (MaHang, ...) SELECT T.c.value('(MaHang/text())[1]', 'varchar(10)'), ...
        /// FROM @x.nodes('/DanhSachHangHoa/HangHoa') AS T(c);</summary>
        public static string CauLenhChenTuXml(Bang b) =>
            "DECLARE @x XML = CAST(@DuLieu AS XML);\n" +
            $"INSERT INTO {b.Ten} ({string.Join(", ", b.Cot.Select(c => c.Ten))})\n" +
            "SELECT " + string.Join(",\n       ", b.Cot.Select(c => $"T.c.value('({c.Ten}/text())[1]', '{c.KieuSql}')")) + "\n" +
            $"FROM @x.nodes('/{b.Goc}/{b.Ten}') AS T(c);";

        public List<KetQuaBang> CapNhatCsdlTuXml()
        {
            // B1: mọi file XML phải hợp lệ theo XSD
            var loi = DanhMucBang.TatCa.SelectMany(b => _xml.KiemTraFile(b).Select(e => $"{b.Ten}.xml: {e}")).ToList();
            if (loi.Count > 0)
                throw new LoiDuLieuException("Có file XML không hợp lệ, không thể cập nhật CSDL.", loi);

            var kq = new List<KetQuaBang>();
            using var con = TaoKetNoi();
            con.Open();
            using DbTransaction tran = con.BeginTransaction();
            try
            {
                // B2: xóa dữ liệu cũ theo thứ tự con → cha (tránh vi phạm khóa ngoại)
                foreach (var b in DanhMucBang.TatCa.Reverse())
                {
                    using var xoa = con.CreateCommand();
                    xoa.Transaction = tran;
                    xoa.CommandText = $"DELETE FROM {b.Ten}";
                    xoa.ExecuteNonQuery();
                }

                // B3: chèn dữ liệu từ XML theo thứ tự cha → con
                foreach (var b in DanhMucBang.TatCa)
                {
                    using var cmd = con.CreateCommand();
                    cmd.Transaction = tran;
                    cmd.CommandText = CauLenhChenTuXml(b);
                    var p = cmd.CreateParameter();
                    p.ParameterName = "@DuLieu";
                    p.DbType = DbType.String;
                    p.Size = -1;                                       // nvarchar(max)
                    p.Value = _xml.Mo(b).DocumentElement!.OuterXml;    // bỏ khai báo <?xml ...?>
                    cmd.Parameters.Add(p);
                    int soDong = cmd.ExecuteNonQuery();
                    kq.Add(new KetQuaBang { Bang = b.Ten, SoBanGhi = soDong });
                }
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
            return kq;
        }
    }
}
