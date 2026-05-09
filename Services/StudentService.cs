namespace bai_3_lop.Services;

/// <summary>
/// Triển khai nghiệp vụ đăng ký chuyên ngành.
/// Đăng ký dưới dạng Singleton để bộ đếm tồn tại suốt vòng đời ứng dụng.
/// </summary>
public sealed class StudentService : IStudentService
{
    // ─── Danh sách chuyên ngành cố định (readonly) ────────────────────────────
    private static readonly Dictionary<string, string> _danhSachNganh = new(StringComparer.OrdinalIgnoreCase)
    {
        { "CNPM", "Công nghệ phần mềm"  },
        { "HTTT", "Hệ thống thông tin"  },
        { "ANM",  "An ninh mạng"         },
        { "TTNT", "Trí tuệ nhân tạo"    },
        { "MMT",  "Mạng máy tính"        },
    };

    // ─── Bộ đếm SV theo ngành (thread-safe) ───────────────────────────────────
    private readonly Dictionary<string, int> _soLuong =
        _danhSachNganh.Keys.ToDictionary(k => k, _ => 0, StringComparer.OrdinalIgnoreCase);

    private readonly Lock _lock = new();

    // ─── IStudentService implementation ───────────────────────────────────────

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, string> GetDanhSachNganh()
        => _danhSachNganh;

    /// <inheritdoc/>
    public bool IsNganhHopLe(string maNganh)
        => !string.IsNullOrWhiteSpace(maNganh) && _danhSachNganh.ContainsKey(maNganh);

    /// <inheritdoc/>
    public string GetTenNganh(string maNganh)
        => _danhSachNganh.TryGetValue(maNganh, out var ten) ? ten : maNganh;

    /// <inheritdoc/>
    public int DangKy(string maNganh)
    {
        if (!IsNganhHopLe(maNganh))
            throw new ArgumentException($"Chuyên ngành '{maNganh}' không hợp lệ.", nameof(maNganh));

        lock (_lock)
        {
            _soLuong[maNganh]++;
            return _soLuong[maNganh];
        }
    }
}
