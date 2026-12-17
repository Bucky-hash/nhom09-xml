using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using QuanLyKhoHang.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC: mặc định mọi trang đều yêu cầu đăng nhập
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AuthorizeFilter()));

// Đăng nhập bằng cookie, tài khoản lấy từ TaiKhoan.xml
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/XacThuc/DangNhap";
        o.AccessDeniedPath = "/XacThuc/TuChoi";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

// Các lớp xử lý XML / XSLT / CSDL
builder.Services.AddSingleton<XmlDataService>();
builder.Services.AddSingleton<XsltService>();
builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton<KhoService>();
builder.Services.AddSingleton<TaiKhoanService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Loi");

// Hiển thị số, tiền theo kiểu Việt Nam (1.290.000)
var vi = new CultureInfo("vi-VN");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(vi),
    SupportedCultures = new[] { vi },
    SupportedUICultures = new[] { vi }
});

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
