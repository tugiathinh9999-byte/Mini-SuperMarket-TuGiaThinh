using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class CheckoutRequestDto
{
    // Có thể bỏ qua khi dùng POS. Nếu có, tên phải khớp với tài khoản trong JWT.
    public string? CashierUsername { get; set; }

    [Range(0, int.MaxValue)]
    public int CustomerId { get; set; }

    public decimal? ExpectedTotal { get; set; }

    [Required, MinLength(1)]
    public List<CartItemCheckoutDto> Items { get; set; } = [];
}

public sealed class CartItemCheckoutDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }
}

public record CheckoutResult(int OrderId, int CustomerId, int UserId, string EmployeeName,
    DateTime OrderDate, decimal TotalAmount, int RewardPointsAdded, List<OrderDetail> Details)
{
    public bool Success => true;
    public string Message => "Thanh toán thành công!";
    public string Status => "Đã thanh toán";
    public decimal FinalAmount => TotalAmount;
    public string OrderCode => $"HD{OrderId:D10}";
    public long TotalItems => Details.Sum(d => (long)d.Quantity);
}
