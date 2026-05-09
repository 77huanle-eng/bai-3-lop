using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using bai_3_lop.Models;

namespace bai_3_lop.Controllers;

/// <summary>
/// Controller trang chủ — hiển thị thông tin sản phẩm mẫu.
/// </summary>
public sealed class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // GET /Home/Index
    public IActionResult Index()
    {
        var sanPham = new SanPhamViewModel
        {
            TenSanPham = "Áo Thun Nam Basic",
            GiaBan     = 199_000,
            AnhMoTa    = "/images/ao_thun_nam.png"
        };

        return View(sanPham);
    }

    // GET /Home/Privacy
    public IActionResult Privacy() => View();

    // GET /Home/Error
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        _logger.LogError("Error page displayed. RequestId: {RequestId}", requestId);
        return View(new ErrorViewModel { RequestId = requestId });
    }
}
