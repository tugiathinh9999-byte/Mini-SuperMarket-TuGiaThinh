using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class ThuRollback
{
    public static void Run(string connection)
    {
        using var db = new SqlConnection(connection);
        db.Open();
        using var tx = db.BeginTransaction();
        using var read = new SqlCommand("SELECT StockQuantity FROM dbo.Products WITH (UPDLOCK) WHERE ProductId=1", db, tx);
        int before = (int)(read.ExecuteScalar() ?? throw new InvalidOperationException("Không có SP 1."));
        using var update = new SqlCommand("""
            UPDATE dbo.Products SET StockQuantity=StockQuantity-1 WHERE ProductId=1 AND StockQuantity>0
            """, db, tx);
        if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("SP 1 hết hàng.");
        Console.WriteLine($"SP 1 trước: {before}, trong giao dịch: {read.ExecuteScalar()}");
        try
        {
            // Cố tình tạo lỗi tại bước thứ hai, không có đường commit trong bài mô phỏng.
            using var fail = new SqlCommand("THROW 50001, N'SP 2 hết hàng (mô phỏng)', 1;", db, tx);
            fail.ExecuteNonQuery();
        }
        catch (SqlException ex) when (ex.Number == 50001)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            tx.Rollback();
        }
        using var verify = new SqlCommand("SELECT StockQuantity FROM dbo.Products WHERE ProductId=1", db);
        int after = (int)verify.ExecuteScalar()!;
        Console.WriteLine($"SP 1 sau Rollback: {after}");
        if (after != before) throw new InvalidOperationException("Tồn kho đã thay đổi.");
    }
}
