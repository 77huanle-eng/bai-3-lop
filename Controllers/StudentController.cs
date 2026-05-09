using Microsoft.AspNetCore.Mvc;
using bai_3_lop.Models;
using bai_3_lop.Services;

namespace bai_3_lop.Controllers;

/// <summary>
/// Quản lý chức năng đăng ký chuyên ngành cho sinh viên Khoa CNTT.
/// Business logic được delegate hoàn toàn sang <see cref="IStudentService"/>.
/// </summary>
public sealed class StudentController : Controller
{
    private readonly IStudentService _studentService;
    private readonly ILogger<StudentController> _logger;

    public StudentController(IStudentService studentService, ILogger<StudentController> logger)
    {
        _studentService = studentService;
        _logger         = logger;
    }

    // ──────────────────────────────────────────────────────────────
    // GET /Student/Index — Hiển thị form đăng ký
    // ──────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Index()
    {
        ViewBag.DanhSachNganh = _studentService.GetDanhSachNganh();
        return View(new SinhVienViewModel());
    }

    // ──────────────────────────────────────────────────────────────
    // POST /Student/Index — Xử lý đăng ký → redirect ShowKQ
    // ──────────────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(SinhVienViewModel model)
    {
        // Server-side validation
        if (!ModelState.IsValid)
        {
            ViewBag.DanhSachNganh = _studentService.GetDanhSachNganh();
            return View(model);
        }

        // Validate chuyên ngành nằm trong danh sách cho phép
        if (!_studentService.IsNganhHopLe(model.ChuyenNganh))
        {
            _logger.LogWarning("Chuyên ngành không hợp lệ: {ChuyenNganh}", model.ChuyenNganh);
            ModelState.AddModelError(nameof(model.ChuyenNganh), "Chuyên ngành không hợp lệ.");
            ViewBag.DanhSachNganh = _studentService.GetDanhSachNganh();
            return View(model);
        }

        // Đăng ký (tăng bộ đếm) qua service
        var soLuong = _studentService.DangKy(model.ChuyenNganh);
        var tenNganh = _studentService.GetTenNganh(model.ChuyenNganh);

        _logger.LogInformation(
            "SV đăng ký: MSSV={MSSV}, Ngành={Nganh}, SoLuong={SoLuong}",
            model.MSSV, model.ChuyenNganh, soLuong);

        // Truyền kết quả qua TempData (an toàn với redirect)
        TempData["MSSV"]        = model.MSSV.Trim();
        TempData["HoTen"]       = model.HoTen.Trim();
        TempData["ChuyenNganh"] = model.ChuyenNganh.ToUpperInvariant();
        TempData["TenNganh"]    = tenNganh;
        TempData["SoLuong"]     = soLuong;

        return RedirectToAction(nameof(ShowKQ));
    }

    // ──────────────────────────────────────────────────────────────
    // GET /Student/ShowKQ — Hiển thị kết quả đăng ký
    // ──────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult ShowKQ()
    {
        // Guard: nếu truy cập trực tiếp không qua form → về Index
        if (TempData["MSSV"] is not string mssv || string.IsNullOrEmpty(mssv))
        {
            _logger.LogWarning("ShowKQ truy cập trực tiếp, redirect về Index.");
            return RedirectToAction(nameof(Index));
        }

        var vm = new ShowKQViewModel
        {
            MSSV             = mssv,
            HoTen            = TempData["HoTen"]?.ToString()       ?? string.Empty,
            ChuyenNganh      = TempData["ChuyenNganh"]?.ToString() ?? string.Empty,
            TenNganh         = TempData["TenNganh"]?.ToString()    ?? string.Empty,
            SoLuongCungNganh = TempData["SoLuong"] is int n ? n : 0,
        };

        return View(vm);
    }
}
