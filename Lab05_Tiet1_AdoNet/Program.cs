using System.Text;
using System.Text.Json;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;
var connection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
if (string.IsNullOrWhiteSpace(connection))
{
    var root = new DirectoryInfo(AppContext.BaseDirectory);
    while (root != null && !Directory.Exists(Path.Combine(root.FullName, "MiniSupermarket.API")))
        root = root.Parent;
    if (root == null) throw new InvalidOperationException("Hãy đặt ConnectionStrings__DefaultConnection.");
    using var config = JsonDocument.Parse(File.ReadAllText(Path.Combine(root.FullName, "MiniSupermarket.API", "appsettings.json")));
    connection = config.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection").GetString()!;
}

Console.WriteLine("1. Đếm sản phẩm   2. Đặt tồn kho   3. Danh sách sản phẩm   4. Thử Rollback");
try
{
    switch (args.FirstOrDefault() ?? Console.ReadLine())
    {
        case "1": Bai1_DemSanPham_Scalar.Run(connection); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connection); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connection); break;
        case "4": ThuRollback.Run(connection); break;
        default: Console.WriteLine("Chọn 1 đến 4."); break;
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.Message);
    Environment.ExitCode = 1;
}
