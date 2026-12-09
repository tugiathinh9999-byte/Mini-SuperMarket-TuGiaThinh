namespace MiniSupermarket.API.Models
{
    public class Customer
    {
        // Mã khách hàng
        public int CustomerId { get; set; }

        // Tên khách hàng
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ
        public string? Address { get; set; }

        // Điểm tích lũy
        public int RewardPoints { get; set; } = 0;

        // Hạng thành viên
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}