using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHang.Services;

namespace QuanLyKhoHang.Controllers
{
    public class HomeController : BaseController
    {
        private readonly KhoService _kho;
        public HomeController(KhoService kho) => _kho = kho;

        public IActionResult Index() => View(_kho.ThongKeTrangChu());

        [AllowAnonymous]
        public IActionResult Loi() => View();
    }
}
