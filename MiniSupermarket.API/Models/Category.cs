namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn nhóm hàng hóa
    public class Category
    {
        // Mã định danh nhóm hàng
        public int CategoryId { get; set; }

        // Tên nhóm hàng
        public string CategoryName { get; set; } = string.Empty;

        // Mô tả chi tiết nhóm hàng
        public string? Description { get; set; }
    }
}