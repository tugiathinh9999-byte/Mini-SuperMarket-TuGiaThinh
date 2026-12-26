using Microsoft.Data.SqlClient;
using System.Data;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai2_CapNhatTonKho_NonQuery
{
    public static void Run(string connection)
    {
        Console.Write("Mã sản phẩm: ");
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            throw new ArgumentException("Mã không hợp lệ.");
        Console.Write("Tồn kho mới: ");
        if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
            throw new ArgumentException("Tồn kho phải là số nguyên không âm.");
        using var db = new SqlConnection(connection);
        Console.Write($"Ghi tồn kho SP {id} = {stock} vào {db.Database}? Nhập CO để lưu: ");
        if (Console.ReadLine() != "CO") return;
        db.Open();
        using var cmd = new SqlCommand("UPDATE dbo.Products SET StockQuantity=@Stock WHERE ProductId=@Id", db);
        cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = stock;
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        Console.WriteLine($"Số dòng đã cập nhật: {cmd.ExecuteNonQuery()}");
    }
}
