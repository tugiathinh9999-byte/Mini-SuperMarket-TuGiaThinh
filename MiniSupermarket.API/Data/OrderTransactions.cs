using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;
using System.Security.Claims;

namespace MiniSupermarket.API.Data;

// Hai đường dẫn Orders và Checkout dùng chung một giao dịch, tránh trừ kho hoặc cấp điểm hai lần.
public sealed class OrderTransactions(IConfiguration config, ILogger<OrderTransactions> logger)
{
    private sealed class Rejected(string message, int status = 400) : Exception(message)
    {
        public int Status { get; } = status;
    }

    private static SqlCommand Command(SqlTransaction tx, string sql, params (string Name, int Value)[] args)
    {
        var cmd = new SqlCommand(sql, tx.Connection, tx);
        foreach (var (name, value) in args)
            cmd.Parameters.Add(name, SqlDbType.Int).Value = value;
        return cmd;
    }

    private static void Money(SqlCommand cmd, string name, decimal amount)
    {
        var p = cmd.Parameters.Add(name, SqlDbType.Decimal);
        p.Precision = 18;
        p.Scale = 2;
        p.Value = amount;
    }

    private async Task<IActionResult> Execute(ClaimsPrincipal principal, bool adminOnly,
        Func<SqlTransaction, int, Task<object>> work)
    {
        if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out int userId) || userId < 1)
            return new UnauthorizedResult();
        if (!principal.IsInRole("Admin") && (adminOnly || !principal.IsInRole("Cashier")))
            return new ForbidResult();

        await using var db = new SqlConnection(config.GetConnectionString("DefaultConnection"));
        await db.OpenAsync();
        await using var tx = (SqlTransaction)await db.BeginTransactionAsync();
        try
        {
            await using var check = Command(tx, """
                SELECT Role FROM dbo.Users WITH (HOLDLOCK) WHERE UserId=@id AND IsActive=1
                """, ("@id", userId));
            if (await check.ExecuteScalarAsync() is not string role || !principal.IsInRole(role))
                throw new Rejected("Tài khoản bị khóa hoặc quyền đã thay đổi.", 403);

            var result = await work(tx, userId);
            await tx.CommitAsync();
            return new OkObjectResult(result);
        }
        catch (Exception ex)
        {
            try
            {
                if (tx.Connection != null) await tx.RollbackAsync();
            }
            catch (Exception rollbackError)
            {
                logger.LogError(rollbackError, "Không xác nhận được rollback.");
                return new ObjectResult(new { success = false, message = "Hãy kiểm tra hóa đơn trước khi thử lại." })
                    { StatusCode = 500 };
            }
            if (ex is Rejected error)
                return new ObjectResult(new { success = false, message = error.Message, errorDetail = error.Message })
                    { StatusCode = error.Status };
            logger.LogError(ex, "Lỗi giao dịch hóa đơn của nhân viên {UserId}", userId);
            return new ObjectResult(new { success = false, message = "Lỗi giao dịch. Hãy kiểm tra hóa đơn trước khi thử lại." })
                { StatusCode = 500 };
        }
    }

    public Task<IActionResult> Sell(ClaimsPrincipal principal, CheckoutRequestDto request, bool legacy = false) =>
        Execute(principal, false, async (tx, userId) =>
        {
            if (request.CustomerId < 0 || request.Items is not { Count: > 0 } ||
                request.Items.Any(i => i == null || i.ProductId <= 0 || i.Quantity <= 0))
                throw new Rejected("Giỏ hàng hoặc khách hàng không hợp lệ.");

            await using var staff = Command(tx, "SELECT Username, FullName FROM dbo.Users WHERE UserId=@id", ("@id", userId));
            string employee;
            await using (var r = await staff.ExecuteReaderAsync())
            {
                if (!await r.ReadAsync() || (!string.IsNullOrWhiteSpace(request.CashierUsername) &&
                    !string.Equals(request.CashierUsername.Trim(), r.GetString(0), StringComparison.OrdinalIgnoreCase)))
                    throw new Rejected("Tên nhân viên không khớp với phiên đăng nhập.", 403);
                employee = r.GetString(1);
            }

            // Khách vãng lai dùng chung bản ghi đã quy ước ở Lab 4, không được cộng điểm.
            await using var customer = Command(tx, """
                IF @id=0
                BEGIN
                    SELECT @id=CustomerId FROM dbo.Customers WITH (UPDLOCK,HOLDLOCK) WHERE PhoneNumber=@guest;
                    IF @id=0
                    BEGIN
                        INSERT dbo.Customers(CustomerName,PhoneNumber,MembershipRank,RewardPoints)
                        VALUES(N'Khách vãng lai',@guest,N'Chuẩn',0);
                        SET @id=CONVERT(int,SCOPE_IDENTITY());
                    END
                END
                SELECT CustomerId, PhoneNumber FROM dbo.Customers WITH (UPDLOCK) WHERE CustomerId=@id;
                """, ("@id", request.CustomerId));
            customer.Parameters.Add("@guest", SqlDbType.VarChar, 15).Value = Customer.GuestPhone;
            int customerId;
            bool guest;
            await using (var r = await customer.ExecuteReaderAsync())
            {
                if (!await r.ReadAsync()) throw new Rejected("Khách hàng không tồn tại.");
                customerId = r.GetInt32(0);
                guest = r.GetString(1) == Customer.GuestPhone;
            }

            DateTime date = DateTime.UtcNow.AddHours(7);
            await using var insert = Command(tx, """
                INSERT dbo.Orders(CustomerId,UserId,OrderDate,TotalAmount,RewardPoints,Status)
                OUTPUT INSERTED.OrderId VALUES(@customer,@user,@date,0,0,N'Đã thanh toán')
                """, ("@customer", customerId), ("@user", userId));
            insert.Parameters.Add("@date", SqlDbType.DateTime2).Value = date;
            int id = (int)(await insert.ExecuteScalarAsync())!;
            decimal total = 0;
            var details = new List<OrderDetail>();

            // Gộp mã trùng, khóa sản phẩm theo thứ tự cố định và chỉ trừ nếu vẫn đủ hàng.
            foreach (var group in request.Items.GroupBy(i => i.ProductId).OrderBy(g => g.Key))
            {
                long sum = group.Sum(i => (long)i.Quantity);
                if (sum > int.MaxValue) throw new Rejected("Số lượng vượt giới hạn.");
                int qty = (int)sum;
                await using var stock = Command(tx, """
                    UPDATE dbo.Products SET StockQuantity=StockQuantity-@qty
                    OUTPUT INSERTED.Price
                    WHERE ProductId=@product AND StockQuantity>=@qty AND Price>0
                    """, ("@product", group.Key), ("@qty", qty));
                if (await stock.ExecuteScalarAsync() is not decimal price)
                    throw new Rejected($"Sản phẩm #{group.Key} không tồn tại, giá không hợp lệ hoặc không đủ tồn kho. Đã hoàn tác giao dịch.", legacy ? 409 : 400);
                if (group.Any(i => i.UnitPrice.HasValue && i.UnitPrice != price))
                    throw new Rejected($"Giá sản phẩm #{group.Key} đã thay đổi. Hãy tải lại giỏ hàng.", 409);
                decimal subtotal = price * qty;
                total += subtotal;
                if (total >= 10000000000000000m) throw new Rejected("Tổng tiền vượt giới hạn.");

                await using var line = Command(tx, """
                    INSERT dbo.OrderDetails(OrderId,ProductId,Quantity,UnitPrice,SubTotal)
                    OUTPUT INSERTED.OrderDetailId VALUES(@order,@product,@qty,@price,@subtotal)
                    """, ("@order", id), ("@product", group.Key), ("@qty", qty));
                Money(line, "@price", price);
                Money(line, "@subtotal", subtotal);
                details.Add(new OrderDetail
                {
                    OrderDetailId = (int)(await line.ExecuteScalarAsync())!, OrderId = id,
                    ProductId = group.Key, Quantity = qty, UnitPrice = price, SubTotal = subtotal
                });
            }

            if (request.ExpectedTotal.HasValue && request.ExpectedTotal.Value != total)
                throw new Rejected("Giá bán đã thay đổi. Hãy tải lại giỏ hàng.", 409);

            if (!guest && total / 10000m >= 1000001m) throw new Rejected("Điểm vượt giới hạn.");
            int points = guest ? 0 : (int)(total / 10000m);
            if (points > 0)
            {
                await using var reward = Command(tx, """
                    UPDATE dbo.Customers SET RewardPoints=RewardPoints+@points
                    WHERE CustomerId=@customer AND RewardPoints<=1000000-@points
                    """, ("@customer", customerId), ("@points", points));
                if (await reward.ExecuteNonQueryAsync() != 1) throw new Rejected("Điểm vượt giới hạn hồ sơ khách hàng.");
            }
            await using var finish = Command(tx, """
                UPDATE dbo.Orders SET TotalAmount=@total, RewardPoints=@points WHERE OrderId=@id
                """, ("@points", points), ("@id", id));
            Money(finish, "@total", total);
            if (await finish.ExecuteNonQueryAsync() != 1) throw new Rejected("Không lưu được hóa đơn.");
            return new CheckoutResult(id, customerId, userId, employee, date, total, points, details);
        });

    public Task<IActionResult> Cancel(ClaimsPrincipal principal, int id, bool remove) =>
        Execute(principal, true, async (tx, _) =>
        {
            // Khóa hóa đơn đến khi kết thúc để hai yêu cầu hủy không hoàn kho hai lần.
            await using var find = Command(tx, """
                SELECT CustomerId, RewardPoints, Status FROM dbo.Orders WITH (UPDLOCK) WHERE OrderId=@id
                """, ("@id", id));
            int customerId, points;
            await using (var r = await find.ExecuteReaderAsync())
            {
                if (!await r.ReadAsync()) throw new Rejected("Không tìm thấy hóa đơn.", 404);
                if (r.GetString(2) != "Đã thanh toán") throw new Rejected("Hóa đơn không thể hủy.", 409);
                customerId = r.GetInt32(0);
                points = r.GetInt32(1);
            }

            if (points > 0)
            {
                await using var deduct = Command(tx, """
                    UPDATE dbo.Customers SET RewardPoints=CASE WHEN RewardPoints>=@pts THEN RewardPoints-@pts ELSE 0 END
                    WHERE CustomerId=@customer
                    """, ("@pts", points), ("@customer", customerId));
                if (await deduct.ExecuteNonQueryAsync() != 1) throw new Rejected("Không thể hoàn điểm.");
            }
            await using var read = Command(tx, """
                SELECT ProductId, Quantity FROM dbo.OrderDetails WHERE OrderId=@id ORDER BY ProductId
                """, ("@id", id));
            var items = new List<(int Product, int Qty)>();
            await using (var r = await read.ExecuteReaderAsync())
                while (await r.ReadAsync()) items.Add((r.GetInt32(0), r.GetInt32(1)));
            if (items.Count == 0) throw new Rejected("Hóa đơn thiếu chi tiết.");

            foreach (var item in items)
            {
                if (item.Qty <= 0) throw new Rejected("Số lượng hoàn kho không hợp lệ.");
                await using var restore = Command(tx, """
                    UPDATE dbo.Products SET StockQuantity=StockQuantity+@qty
                    WHERE ProductId=@product AND StockQuantity<=2147483647-@qty
                    """, ("@qty", item.Qty), ("@product", item.Product));
                if (await restore.ExecuteNonQueryAsync() != 1) throw new Rejected("Không thể hoàn kho.", 409);
            }

            if (remove)
            {
                await using var delete = Command(tx, "DELETE dbo.OrderDetails WHERE OrderId=@id", ("@id", id));
                if (await delete.ExecuteNonQueryAsync() != items.Count) throw new Rejected("Chi tiết hóa đơn đã thay đổi.");
            }
            await using var end = Command(tx, remove
                ? "DELETE dbo.Orders WHERE OrderId=@id"
                : "UPDATE dbo.Orders SET Status=N'Đã hủy' WHERE OrderId=@id", ("@id", id));
            if (await end.ExecuteNonQueryAsync() != 1) throw new Rejected("Không thể hủy hóa đơn.");
            return new { success = true, message = "Đã hoàn kho và thu hồi điểm.", orderId = id, status = "Đã hủy" };
        });
}
