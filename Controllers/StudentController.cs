using Microsoft.AspNetCore.Mvc;
using bai_3_lop.Models;

namespace bai_3_lop.Controllers;

/// <summary>
/// Quản lý chức năng đăng ký chuyên ngành cho sinh viên khoa CNTT.
/// </summary>
public class StudentController : Controller
{
    // Danh sách chuyên ngành hợp lệ: mã → tên đầy đủ
    private static readonly Dictionary<string, string> DanhSachNganh = new()
    {
        { "CNPM", "Công nghệ phần mềm" },
        { "HTTT", "Hệ thống thông tin" },
        { "ANM",  "An ninh mạng"        },
        { "TTNT", "Trí tuệ nhân tạo"    },
        { "MMT",  "Mạng máy tính"       }
    };

    // Bộ đếm SV theo ngành - dùng lock để thread-safe
    private static readonly Dictionary<string, int> _soLuongDangKy =
        DanhSachNganh.Keys.ToDictionary(k => k, _ => 0);

    private static readonly object _lock = new();

    // ─────────────────────────────────────────────────────
    // GET: /Student/Index — Hiển thị form đăng ký
    // ─────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Index()
    {
        ViewBag.DanhSachNganh = DanhSachNganh;
        return View(new SinhVienViewModel());
    }

    // ─────────────────────────────────────────────────────
    // POST: /Student/Index — Xử lý đăng ký, redirect ShowKQ
    // ─────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(SinhVienViewModel model)
    {
        // Trả về form nếu dữ liệu không hợp lệ
        if (!ModelState.IsValid)
        {
            ViewBag.DanhSachNganh = DanhSachNganh;
            return View(model);
        }

        // Validate chuyên ngành nằm trong danh sách cho phép
        if (!DanhSachNganh.ContainsKey(model.ChuyenNganh))
        {
            ModelState.AddModelError(nameof(model.ChuyenNganh), "Chuyên ngành không hợp lệ.");
            ViewBag.DanhSachNganh = DanhSachNganh;
            return View(model);
        }

        // Tăng bộ đếm thread-safe
        int soLuong;
        lock (_lock)
        {
            _soLuongDangKy[model.ChuyenNganh]++;
            soLuong = _soLuongDangKy[model.ChuyenNganh];
        }

        // Truyền kết quả qua TempData (kiểu nguyên thủy, an toàn với redirect)
        TempData["MSSV"]         = model.MSSV;
        TempData["HoTen"]        = model.HoTen;
        TempData["ChuyenNganh"]  = model.ChuyenNganh;
        TempData["TenNganh"]     = DanhSachNganh[model.ChuyenNganh];
        TempData["SoLuong"]      = soLuong;

        return RedirectToAction(nameof(ShowKQ));
    }

    // ─────────────────────────────────────────────────────
    // GET: /Student/ShowKQ — Hiển thị kết quả đăng ký
    // ─────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult ShowKQ()
    {
        // Nếu không có dữ liệu (truy cập trực tiếp) → quay về form
        if (TempData["MSSV"] is null)
            return RedirectToAction(nameof(Index));

        var vm = new ShowKQViewModel
        {
            MSSV            = TempData["MSSV"]?.ToString()        ?? string.Empty,
            HoTen           = TempData["HoTen"]?.ToString()       ?? string.Empty,
            ChuyenNganh     = TempData["ChuyenNganh"]?.ToString() ?? string.Empty,
            TenNganh        = TempData["TenNganh"]?.ToString()    ?? string.Empty,
            SoLuongCungNganh = TempData["SoLuong"] is int n ? n : 0
        };

        return View(vm);
    }
}
