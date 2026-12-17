using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHang.Services;

namespace QuanLyKhoHang.Controllers
{
    /// <summary>Lớp cha cho các controller: hiển thị thông báo, lấy thông tin người đăng nhập.</summary>
    public abstract class BaseController : Controller
    {
        protected void ThanhCong(string thongBao) => TempData["ThanhCong"] = thongBao;

        protected void BaoLoi(string thongBao, IEnumerable<string>? chiTiet = null)
        {
            TempData["Loi"] = thongBao;
            if (chiTiet != null && chiTiet.Any()) TempData["LoiChiTiet"] = string.Join("\n", chiTiet);
        }

        protected void BaoLoi(LoiDuLieuException ex) => BaoLoi(ex.Message, ex.ChiTiet);

        /// <summary>Đưa lỗi nghiệp vụ / lỗi XSD vào ModelState để hiện ngay trên form.</summary>
        protected void ThemLoi(LoiDuLieuException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            foreach (var c in ex.ChiTiet) ModelState.AddModelError(string.Empty, c);
        }

        protected string MaNV => User.FindFirstValue("MaNV") ?? "";
        protected string HoTen => User.FindFirstValue(ClaimTypes.GivenName) ?? User.Identity?.Name ?? "";
    }
}
