using System.Xml;
using QuanLyKhoHang.Models;
using B = QuanLyKhoHang.Models.DanhMucBang;

namespace QuanLyKhoHang.Services
{
    /// <summary>
    /// Nghiệp vụ kho: tra cứu có ghép (join) dữ liệu giữa các file XML, lập / hủy phiếu nhập - xuất
    /// và tự động cập nhật số lượng tồn trong HangHoa.xml.
    /// </summary>
    public class KhoService
    {
        private readonly XmlDataService _xml;
        public KhoService(XmlDataService xml) => _xml = xml;

        // ---------------------------------------------------------------- TRA CỨU
        public List<HangHoa> DanhSachHangHoa(string? tuKhoa = null, string? maLoai = null, bool chiSapHet = false)
        {
            var ds = _xml.TimKiem<HangHoa>(B.HangHoa, tuKhoa, "MaHang", "TenHang");
            if (!string.IsNullOrEmpty(maLoai)) ds = ds.Where(h => h.MaLoai == maLoai).ToList();
            if (chiSapHet) ds = ds.Where(h => h.SapHet).ToList();
            var loai = _xml.DocTatCa<LoaiHang>(B.LoaiHang).ToDictionary(l => l.MaLoai, l => l.TenLoai);
            ds.ForEach(h => h.TenLoai = loai.GetValueOrDefault(h.MaLoai, "?"));
            return ds;
        }

        private Dictionary<string, HangHoa> TuDienHang() => _xml.DocTatCa<HangHoa>(B.HangHoa).ToDictionary(h => h.MaHang);
        private Dictionary<string, string> TenNhanVien() => _xml.DocTatCa<NhanVien>(B.NhanVien).ToDictionary(n => n.MaNV, n => n.HoTen);

        /// <summary>Điều kiện XPath lọc theo khoảng ngày: translate(NgayNhap,'-','') &gt;= 20261001</summary>
        private static string? DieuKienNgay(string cot, DateTime? tu, DateTime? den)
        {
            var dk = new List<string>();
            if (tu.HasValue) dk.Add($"number(translate({cot}, '-', '')) >= {tu:yyyyMMdd}");
            if (den.HasValue) dk.Add($"number(translate({cot}, '-', '')) <= {den:yyyyMMdd}");
            return dk.Count == 0 ? null : string.Join(" and ", dk);
        }

        public List<PhieuNhap> DanhSachPhieuNhap(DateTime? tu = null, DateTime? den = null, string? maNCC = null)
        {
            string? dk = DieuKienNgay("NgayNhap", tu, den);
            if (!string.IsNullOrEmpty(maNCC))
                dk = (dk == null ? "" : dk + " and ") + $"MaNCC={XmlDataService.XPathChuoi(maNCC)}";
            var ds = _xml.DocTatCa<PhieuNhap>(B.PhieuNhap, dk);
            var ncc = _xml.DocTatCa<NhaCungCap>(B.NhaCungCap).ToDictionary(n => n.MaNCC, n => n.TenNCC);
            var nv = TenNhanVien();
            var hang = TuDienHang();
            var ct = _xml.DocTatCa<ChiTietPhieuNhap>(B.ChiTietPhieuNhap).ToLookup(c => c.MaPN);
            foreach (var p in ds)
            {
                p.TenNCC = ncc.GetValueOrDefault(p.MaNCC, p.MaNCC);
                p.TenNV = nv.GetValueOrDefault(p.MaNV, p.MaNV);
                p.ChiTiet = ct[p.MaPN].ToList();
                foreach (var c in p.ChiTiet)
                {
                    c.TenHang = hang.TryGetValue(c.MaHang, out var h) ? h.TenHang : c.MaHang;
                    c.DonViTinh = h?.DonViTinh;
                }
            }
            return ds.OrderByDescending(p => p.NgayNhap).ThenByDescending(p => p.MaPN).ToList();
        }

        public List<PhieuXuat> DanhSachPhieuXuat(DateTime? tu = null, DateTime? den = null, string? tuKhoa = null)
        {
            var ds = _xml.DocTatCa<PhieuXuat>(B.PhieuXuat, DieuKienNgay("NgayXuat", tu, den));
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                ds = ds.Where(p => p.NoiNhan.Contains(tuKhoa.Trim(), StringComparison.CurrentCultureIgnoreCase)
                                || p.MaPX.Contains(tuKhoa.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            var nv = TenNhanVien();
            var hang = TuDienHang();
            var ct = _xml.DocTatCa<ChiTietPhieuXuat>(B.ChiTietPhieuXuat).ToLookup(c => c.MaPX);
            foreach (var p in ds)
            {
                p.TenNV = nv.GetValueOrDefault(p.MaNV, p.MaNV);
                p.ChiTiet = ct[p.MaPX].ToList();
                foreach (var c in p.ChiTiet)
                {
                    c.TenHang = hang.TryGetValue(c.MaHang, out var h) ? h.TenHang : c.MaHang;
                    c.DonViTinh = h?.DonViTinh;
                }
            }
            return ds.OrderByDescending(p => p.NgayXuat).ThenByDescending(p => p.MaPX).ToList();
        }

        public PhieuNhap? LayPhieuNhap(string ma) => DanhSachPhieuNhap().FirstOrDefault(p => p.MaPN == ma);
        public PhieuXuat? LayPhieuXuat(string ma) => DanhSachPhieuXuat().FirstOrDefault(p => p.MaPX == ma);

        // ---------------------------------------------------------------- LẬP PHIẾU
        /// <summary>Gộp các dòng trùng mã hàng (khóa chính chi tiết là MaPhieu + MaHang).</summary>
        private static List<DongPhieu> GopDong(IEnumerable<DongPhieu> dong) => dong
            .Where(d => !string.IsNullOrWhiteSpace(d.MaHang) && d.SoLuong > 0)
            .GroupBy(d => d.MaHang!)
            .Select(g => new DongPhieu { MaHang = g.Key, SoLuong = g.Sum(x => x.SoLuong), DonGia = g.First().DonGia })
            .ToList();

        private static XmlElement PhanTuCon(XmlElement cha, string ten) =>
            (XmlElement?)cha.SelectSingleNode(ten) ?? throw new LoiDuLieuException($"Thiếu phần tử {ten}");

        /// <summary>Kiểm tra tất cả tài liệu theo XSD trước, rồi mới ghi - tránh tình trạng ghi được file này mà file kia lỗi.</summary>
        private void LuuNhieu(params (Bang bang, XmlDocument doc)[] ds)
        {
            var loi = ds.SelectMany(x => _xml.KiemTraHopLe(x.bang, x.doc).Select(e => $"{x.bang.Ten}.xml: {e}")).ToList();
            if (loi.Count > 0) throw new LoiDuLieuException("Dữ liệu không hợp lệ theo XSD, phiếu chưa được lưu.", loi);
            foreach (var (b, d) in ds) _xml.Luu(b, d);
        }

        public string TaoPhieuNhap(PhieuNhapFormVM vm, string maNV)
        {
            var dong = GopDong(vm.Dong);
            if (dong.Count == 0) throw new LoiDuLieuException("Phiếu nhập phải có ít nhất một mặt hàng.");
            if (_xml.Dem(B.NhaCungCap, $"MaNCC={XmlDataService.XPathChuoi(vm.MaNCC)}") == 0)
                throw new LoiDuLieuException("Nhà cung cấp không tồn tại.");

            lock (XmlDataService.KhoaGhi)
            {
                var docPN = _xml.Mo(B.PhieuNhap);
                var docCT = _xml.Mo(B.ChiTietPhieuNhap);
                var docHH = _xml.Mo(B.HangHoa);

                string ma = _xml.TaoMaMoi(B.PhieuNhap, docPN);
                var pn = new PhieuNhap { MaPN = ma, NgayNhap = vm.NgayNhap, MaNCC = vm.MaNCC, MaNV = maNV, GhiChu = vm.GhiChu };
                docPN.DocumentElement!.AppendChild(_xml.TaoPhanTu(docPN, B.PhieuNhap, XmlMapper.SangTuDien(pn)));

                foreach (var d in dong)
                {
                    XmlElement hang = _xml.TimNode(docHH, B.HangHoa, d.MaHang!)
                        ?? throw new LoiDuLieuException($"Mặt hàng {d.MaHang} không tồn tại.");
                    XmlElement ton = PhanTuCon(hang, "SoLuongTon");
                    ton.InnerText = (int.Parse(ton.InnerText) + d.SoLuong).ToString();   // tăng tồn kho

                    var ct = new ChiTietPhieuNhap { MaPN = ma, MaHang = d.MaHang!, SoLuong = d.SoLuong, DonGiaNhap = d.DonGia };
                    docCT.DocumentElement!.AppendChild(_xml.TaoPhanTu(docCT, B.ChiTietPhieuNhap, XmlMapper.SangTuDien(ct)));
                }
                LuuNhieu((B.PhieuNhap, docPN), (B.ChiTietPhieuNhap, docCT), (B.HangHoa, docHH));
                return ma;
            }
        }

        public string TaoPhieuXuat(PhieuXuatFormVM vm, string maNV)
        {
            var dong = GopDong(vm.Dong);
            if (dong.Count == 0) throw new LoiDuLieuException("Phiếu xuất phải có ít nhất một mặt hàng.");

            lock (XmlDataService.KhoaGhi)
            {
                var docPX = _xml.Mo(B.PhieuXuat);
                var docCT = _xml.Mo(B.ChiTietPhieuXuat);
                var docHH = _xml.Mo(B.HangHoa);

                // Kiểm tra đủ hàng trước khi xuất
                var thieu = new List<string>();
                foreach (var d in dong)
                {
                    XmlElement hang = _xml.TimNode(docHH, B.HangHoa, d.MaHang!)
                        ?? throw new LoiDuLieuException($"Mặt hàng {d.MaHang} không tồn tại.");
                    int ton = int.Parse(PhanTuCon(hang, "SoLuongTon").InnerText);
                    if (ton < d.SoLuong)
                        thieu.Add($"{d.MaHang} - {PhanTuCon(hang, "TenHang").InnerText}: còn {ton}, cần xuất {d.SoLuong}");
                }
                if (thieu.Count > 0) throw new LoiDuLieuException("Không đủ hàng trong kho để xuất.", thieu);

                string ma = _xml.TaoMaMoi(B.PhieuXuat, docPX);
                var px = new PhieuXuat { MaPX = ma, NgayXuat = vm.NgayXuat, MaNV = maNV, NoiNhan = vm.NoiNhan, GhiChu = vm.GhiChu };
                docPX.DocumentElement!.AppendChild(_xml.TaoPhanTu(docPX, B.PhieuXuat, XmlMapper.SangTuDien(px)));

                foreach (var d in dong)
                {
                    XmlElement ton = PhanTuCon(_xml.TimNode(docHH, B.HangHoa, d.MaHang!)!, "SoLuongTon");
                    ton.InnerText = (int.Parse(ton.InnerText) - d.SoLuong).ToString();   // giảm tồn kho
                    var ct = new ChiTietPhieuXuat { MaPX = ma, MaHang = d.MaHang!, SoLuong = d.SoLuong, DonGiaXuat = d.DonGia };
                    docCT.DocumentElement!.AppendChild(_xml.TaoPhanTu(docCT, B.ChiTietPhieuXuat, XmlMapper.SangTuDien(ct)));
                }
                LuuNhieu((B.PhieuXuat, docPX), (B.ChiTietPhieuXuat, docCT), (B.HangHoa, docHH));
                return ma;
            }
        }

        // ---------------------------------------------------------------- HỦY PHIẾU
        public void XoaPhieuNhap(string ma)
        {
            lock (XmlDataService.KhoaGhi)
            {
                var docPN = _xml.Mo(B.PhieuNhap);
                var docCT = _xml.Mo(B.ChiTietPhieuNhap);
                var docHH = _xml.Mo(B.HangHoa);
                XmlElement phieu = _xml.TimNode(docPN, B.PhieuNhap, ma) ?? throw new LoiDuLieuException("Không tìm thấy phiếu nhập.");

                var loi = new List<string>();
                foreach (XmlElement ct in docCT.SelectNodes($"{B.ChiTietPhieuNhap.XPath}[MaPN={XmlDataService.XPathChuoi(ma)}]")!.Cast<XmlElement>().ToList())
                {
                    string maHang = ct["MaHang"]!.InnerText;
                    int sl = int.Parse(ct["SoLuong"]!.InnerText);
                    XmlElement? hang = _xml.TimNode(docHH, B.HangHoa, maHang);
                    if (hang != null)
                    {
                        XmlElement ton = PhanTuCon(hang, "SoLuongTon");
                        int conLai = int.Parse(ton.InnerText) - sl;
                        if (conLai < 0) loi.Add($"{maHang}: tồn hiện tại {ton.InnerText} < số lượng đã nhập {sl}");
                        ton.InnerText = conLai.ToString();
                    }
                    docCT.DocumentElement!.RemoveChild(ct);
                }
                if (loi.Count > 0)
                    throw new LoiDuLieuException("Không thể hủy phiếu nhập vì hàng đã được xuất bớt.", loi);
                docPN.DocumentElement!.RemoveChild(phieu);
                LuuNhieu((B.PhieuNhap, docPN), (B.ChiTietPhieuNhap, docCT), (B.HangHoa, docHH));
            }
        }

        public void XoaPhieuXuat(string ma)
        {
            lock (XmlDataService.KhoaGhi)
            {
                var docPX = _xml.Mo(B.PhieuXuat);
                var docCT = _xml.Mo(B.ChiTietPhieuXuat);
                var docHH = _xml.Mo(B.HangHoa);
                XmlElement phieu = _xml.TimNode(docPX, B.PhieuXuat, ma) ?? throw new LoiDuLieuException("Không tìm thấy phiếu xuất.");

                foreach (XmlElement ct in docCT.SelectNodes($"{B.ChiTietPhieuXuat.XPath}[MaPX={XmlDataService.XPathChuoi(ma)}]")!.Cast<XmlElement>().ToList())
                {
                    XmlElement? hang = _xml.TimNode(docHH, B.HangHoa, ct["MaHang"]!.InnerText);
                    if (hang != null)
                    {
                        XmlElement ton = PhanTuCon(hang, "SoLuongTon");
                        ton.InnerText = (int.Parse(ton.InnerText) + int.Parse(ct["SoLuong"]!.InnerText)).ToString(); // hoàn lại kho
                    }
                    docCT.DocumentElement!.RemoveChild(ct);
                }
                docPX.DocumentElement!.RemoveChild(phieu);
                LuuNhieu((B.PhieuXuat, docPX), (B.ChiTietPhieuXuat, docCT), (B.HangHoa, docHH));
            }
        }

        // ---------------------------------------------------------------- TRANG CHỦ
        public TrangChuVM ThongKeTrangChu()
        {
            var hang = DanhSachHangHoa();
            var pn = DanhSachPhieuNhap();
            var px = DanhSachPhieuXuat();
            var dauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var pnThang = pn.Where(p => p.NgayNhap >= dauThang).ToList();
            var pxThang = px.Where(p => p.NgayXuat >= dauThang).ToList();

            return new TrangChuVM
            {
                TongMatHang = hang.Count,
                TongSoLuongTon = hang.Sum(h => h.SoLuongTon),
                TongGiaTriTon = hang.Sum(h => h.GiaTriTon),
                SoNhaCungCap = _xml.DocTatCa(B.NhaCungCap).Count,
                SoPhieuNhapThang = pnThang.Count,
                SoPhieuXuatThang = pxThang.Count,
                GiaTriNhapThang = pnThang.Sum(p => p.TongTien),
                GiaTriXuatThang = pxThang.Sum(p => p.TongTien),
                HangSapHet = hang.Where(h => h.SapHet).OrderBy(h => h.SoLuongTon).ToList(),
                TonTheoLoai = hang.GroupBy(h => h.TenLoai ?? "?")
                                  .Select(g => new TonTheoLoai(g.Key, g.Count(), g.Sum(h => h.SoLuongTon), g.Sum(h => h.GiaTriTon)))
                                  .OrderByDescending(t => t.GiaTri).ToList(),
                HoatDongGanDay = pn.Select(p => new HoatDong("Nhập", p.MaPN, p.NgayNhap, p.TenNCC ?? "", p.TongTien))
                                   .Concat(px.Select(p => new HoatDong("Xuất", p.MaPX, p.NgayXuat, p.NoiNhan, p.TongTien)))
                                   .OrderByDescending(h => h.Ngay).ThenByDescending(h => h.Ma).Take(6).ToList()
            };
        }
    }
}
