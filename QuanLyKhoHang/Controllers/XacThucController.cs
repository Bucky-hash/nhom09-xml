using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHang.Models;
using QuanLyKhoHang.Services;

namespace QuanLyKhoHang.Controllers
{
    public class XacThucController : BaseController
    {
        private readonly TaiKhoanService _tk;
        public XacThucController(TaiKhoanService tk) => _tk = tk;

        [AllowAnonymous]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new DangNhapVM { ReturnUrl = returnUrl });
        }

        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var tk = _tk.DangNhap(vm.TenDangNhap, vm.MatKhau);
            if (tk == null)
            {
                ModelState.AddModelError(string.Empty, "Sai tên đăng nhập hoặc mật khẩu.");
                return View(vm);
            }
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, tk.TenDangNhap),
                new(ClaimTypes.GivenName, tk.HoTen ?? tk.TenDangNhap),
                new(ClaimTypes.Role, tk.Quyen),
                new("MaNV", tk.MaNV)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl)) return Redirect(vm.ReturnUrl);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(DangNhap));
        }

        public IActionResult DoiMatKhau() => View(new DoiMatKhauVM());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DoiMatKhau(DoiMatKhauVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            try
            {
                _tk.DoiMatKhau(User.Identity!.Name!, vm.MatKhauCu, vm.MatKhauMoi);
                ThanhCong("Đổi mật khẩu thành công.");
                return RedirectToAction("Index", "Home");
            }
            catch (LoiDuLieuException ex) { ThemLoi(ex); return View(vm); }
        }

        [AllowAnonymous]
        public IActionResult TuChoi() => View();
    }
}
