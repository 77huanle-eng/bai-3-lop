using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using bai_3_lop.Models;

namespace bai_3_lop.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var sanPham = new SanPhamViewModel
        {
            TenSanPham = "Áo Thun Nam Basic",
            GiaBan = 199000,
            AnhMoTa = "/images/ao_thun_nam.png"
        };
        return View(sanPham);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
