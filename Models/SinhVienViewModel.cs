using System.ComponentModel.DataAnnotations;

namespace bai_3_lop.Models;

/// <summary>
/// ViewModel nhận dữ liệu từ form đăng ký chuyên ngành.
/// </summary>
public class SinhVienViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã số sinh viên.")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "MSSV phải từ 5 đến 20 ký tự.")]
    [Display(Name = "Mã số sinh viên")]
    public string MSSV { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên phải từ 2 đến 100 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập điểm trung bình.")]
    [Range(0.0, 10.0, ErrorMessage = "Điểm TB phải từ 0 đến 10.")]
    [Display(Name = "Điểm trung bình")]
    public double DiemTB { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn chuyên ngành.")]
    [Display(Name = "Chuyên ngành")]
    public string ChuyenNganh { get; set; } = string.Empty;
}
