CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Username AS CashierUsername, COUNT(*) AS TotalOrders,
           SUM(o.TotalAmount) AS TotalRevenue, SUM(CONVERT(bigint, o.RewardPoints)) AS TotalPointsAwarded
    FROM dbo.Orders o JOIN dbo.Users u ON o.UserId = u.UserId
    WHERE o.Status = N'Đã thanh toán'
    GROUP BY u.Username
    ORDER BY TotalRevenue DESC, u.Username;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate datetime, @ToDate datetime
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Username AS CashierUsername, COUNT(*) AS TotalOrders,
           SUM(o.TotalAmount) AS TotalRevenue, SUM(CONVERT(bigint, o.RewardPoints)) AS TotalPointsAwarded
    FROM dbo.Orders o JOIN dbo.Users u ON o.UserId = u.UserId
    WHERE o.Status = N'Đã thanh toán' AND o.OrderDate >= CONVERT(date, @FromDate)
          AND o.OrderDate < DATEADD(day, 1, CONVERT(date, @ToDate))
    GROUP BY u.Username
    ORDER BY TotalRevenue DESC, u.Username;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5) p.ProductId, p.ProductName, SUM(CONVERT(bigint, d.Quantity)) AS TotalQuantity,
           SUM(d.SubTotal) AS TotalRevenue
    FROM dbo.OrderDetails d JOIN dbo.Products p ON p.ProductId = d.ProductId
    JOIN dbo.Orders o ON d.OrderId = o.OrderId
    WHERE o.Status = N'Đã thanh toán'
    GROUP BY p.ProductId, p.ProductName
    ORDER BY TotalQuantity DESC, p.ProductId;
END
