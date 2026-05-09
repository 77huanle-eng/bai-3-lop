namespace bai_3_lop.Models;

/// <summary>
/// ViewModel truyền kết quả đăng ký sang View ShowKQ.
/// </summary>
public class ShowKQViewModel
{
    public string MSSV { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;

    /// <summary>Mã ngắn: CNPM, HTTT, ANM, TTNT, MMT</summary>
    public string ChuyenNganh { get; set; } = string.Empty;

    /// <summary>Tên đầy đủ của chuyên ngành.</summary>
    public string TenNganh { get; set; } = string.Empty;

    /// <summary>Số sinh viên (kể cả bạn) đã đăng ký cùng ngành trong phiên.</summary>
    public int SoLuongCungNganh { get; set; }
}
