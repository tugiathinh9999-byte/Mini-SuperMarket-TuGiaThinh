using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin")]
public sealed class ReportsController(IConfiguration config) : ControllerBase
{
    [HttpGet("revenue-by-cashier")]
    public Task<IActionResult> ByCashier() => Revenue("dbo.sp_GetRevenueByCashier");

    [HttpGet("revenue-by-date-range")]
    public async Task<IActionResult> ByDateRange(DateTime fromDate, DateTime toDate)
    {
        if (fromDate.Year < 1753 || fromDate.Date > toDate.Date || toDate.Date == DateTime.MaxValue.Date)
            return BadRequest(new { message = "Khoảng ngày không hợp lệ." });
        return await Revenue("dbo.sp_GetRevenueByDateRange", fromDate.Date, toDate.Date);
    }

    private async Task<IActionResult> Revenue(string name, DateTime? from = null, DateTime? to = null)
    {
        await using var db = new SqlConnection(config.GetConnectionString("DefaultConnection"));
        await using var cmd = new SqlCommand(name, db) { CommandType = CommandType.StoredProcedure };
        if (from.HasValue && to.HasValue)
        {
            cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = from.Value;
            cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = to.Value;
        }
        await db.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        var rows = new List<CashierRevenueDto>();
        while (await reader.ReadAsync())
            rows.Add(new(reader.GetString(0), reader.GetInt32(1),
                reader.IsDBNull(2) ? 0 : reader.GetDecimal(2), reader.IsDBNull(3) ? 0 : reader.GetInt64(3)));
        return Ok(rows);
    }

    [HttpGet("top-selling-products")]
    public async Task<IActionResult> TopSelling()
    {
        await using var db = new SqlConnection(config.GetConnectionString("DefaultConnection"));
        await using var cmd = new SqlCommand("dbo.sp_GetTop5SellingProducts", db)
            { CommandType = CommandType.StoredProcedure };
        await db.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        var rows = new List<TopProductDto>();
        while (await reader.ReadAsync())
            rows.Add(new(reader.GetInt32(0), reader.GetString(1),
                reader.IsDBNull(2) ? 0 : reader.GetInt64(2), reader.IsDBNull(3) ? 0 : reader.GetDecimal(3)));
        return Ok(rows);
    }
}
