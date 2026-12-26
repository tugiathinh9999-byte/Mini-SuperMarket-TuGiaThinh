namespace MiniSupermarket.API.Models;

public record CashierRevenueDto(string CashierUsername, int TotalOrders, decimal TotalRevenue, long TotalPointsAwarded);
public record TopProductDto(int ProductId, string ProductName, long TotalQuantity, decimal TotalRevenue);
