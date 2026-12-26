using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniSupermarket.API.Controllers;

public record ProductLookupDto(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity);

[Route("api/ado-products"), ApiController, Authorize(Roles = "Admin,Cashier,Warehouse")]
public sealed class AdoProductController(IConfiguration config) : ControllerBase
{
    private const string Products = "SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM dbo.Products ";
    private SqlConnection Connect() => new(config.GetConnectionString("DefaultConnection"));

    private static ProductLookupDto Read(SqlDataReader r) =>
        new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDecimal(3), r.GetInt32(4));

    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetProductByBarcode(string barcode)
    {
        barcode = barcode.Trim();
        if (barcode.Length is 0 or > 50) return BadRequest(new { message = "Mã vạch không hợp lệ." });
        await using var db = Connect();
        await using var cmd = new SqlCommand(Products + "WHERE Barcode=@Barcode", db);
        cmd.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = barcode;
        await db.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow);
        if (!await reader.ReadAsync()) return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này." });
        return Ok(Read(reader));
    }

    [HttpGet("filter-stock"), Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> FilterStock(int minStock = 50)
    {
        if (minStock <= 0) return BadRequest(new { message = "Ngưỡng tồn kho phải lớn hơn 0." });
        await using var db = Connect();
        await using var cmd = new SqlCommand(Products + "WHERE StockQuantity < @MinStock ORDER BY StockQuantity, ProductId", db);
        cmd.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;
        await db.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        var data = new List<ProductLookupDto>();
        while (await reader.ReadAsync()) data.Add(Read(reader));
        return Ok(data);
    }

    // Fill tự mở và đóng kết nối đang đóng. Duyệt DataTable sau khi đã giải phóng kết nối.
    private DataTable LoadTable(string query)
    {
        using var db = Connect();
        using var adapter = new SqlDataAdapter(query, db);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    [HttpGet("disconnected-cache")]
    public IActionResult DisconnectedCache()
    {
        using var table = LoadTable(Products + "ORDER BY ProductId");
        var data = table.AsEnumerable().Select(r => new ProductLookupDto(r.Field<int>(0),
            r.Field<string>(1)!, r.Field<string>(2)!, r.Field<decimal>(3), r.Field<int>(4))).ToList();
        return Ok(new { totalLoaded = data.Count, cachedAt = DateTimeOffset.Now, data });
    }

    [HttpGet("category-counts"), Authorize(Roles = "Admin,Warehouse")]
    public IActionResult CategoryCounts()
    {
        using var table = LoadTable("SELECT CategoryId, COUNT(*) AS Total FROM dbo.Products GROUP BY CategoryId ORDER BY CategoryId");
        return Ok(table.AsEnumerable().Select(r => new { CategoryId = r.Field<int>(0), Total = r.Field<int>(1) }).ToList());
    }
}
