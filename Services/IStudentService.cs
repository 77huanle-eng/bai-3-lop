using bai_3_lop.Models;

namespace bai_3_lop.Services;

/// <summary>
/// Contract định nghĩa các nghiệp vụ liên quan đến đăng ký chuyên ngành.
/// </summary>
public interface IStudentService
{
    /// <summary>Danh sách chuyên ngành hợp lệ: mã → tên đầy đủ.</summary>
    IReadOnlyDictionary<string, string> GetDanhSachNganh();

    /// <summary>
    /// Đăng ký chuyên ngành cho sinh viên.
    /// Tăng bộ đếm và trả về số lượng SV đã đăng ký cùng ngành (kể cả bạn).
    /// </summary>
    /// <returns>Số lượng SV cùng ngành sau khi đăng ký.</returns>
    int DangKy(string maNganh);

    /// <summary>Kiểm tra mã chuyên ngành có hợp lệ không.</summary>
    bool IsNganhHopLe(string maNganh);

    /// <summary>Lấy tên đầy đủ từ mã chuyên ngành.</summary>
    string GetTenNganh(string maNganh);
}
