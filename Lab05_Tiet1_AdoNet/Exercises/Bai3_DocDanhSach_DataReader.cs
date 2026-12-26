using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai3_DocDanhSach_DataReader
{
    public static void Run(string connection)
    {
        using var db = new SqlConnection(connection);
        db.Open();
        using var cmd = new SqlCommand("""
            SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM dbo.Products ORDER BY ProductId
            """, db);
        using var reader = cmd.ExecuteReader();
        Console.WriteLine("Mã | Mã vạch | Tên sản phẩm | Giá | Tồn");
        while (reader.Read())
            Console.WriteLine($"{reader.GetInt32(0)} | {reader[1]} | {reader[2]} | {reader.GetDecimal(3):N0} | {reader.GetInt32(4)}");
    }
}
