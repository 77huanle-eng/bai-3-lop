namespace bai_3_lop.Models;

public class SanPhamViewModel
{
    // Tên sản phẩm
    public string TenSanPham { get; set; } = string.Empty;

    // Giá bán
    public decimal GiaBan { get; set; }

    // Ảnh mô tả (đường dẫn hoặc URL ảnh)
    public string AnhMoTa { get; set; } = string.Empty;
}
