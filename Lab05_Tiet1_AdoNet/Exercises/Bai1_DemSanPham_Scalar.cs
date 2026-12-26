using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai1_DemSanPham_Scalar
{
    public static void Run(string connection)
    {
        using var db = new SqlConnection(connection);
        db.Open();
        using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Products", db);
        Console.WriteLine($"Tổng số sản phẩm: {cmd.ExecuteScalar()}");
    }
}
