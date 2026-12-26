using System.Security.Claims;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using MiniSupermarket.API.Controllers;
using MiniSupermarket.API.Data;
using MiniSupermarket.WinForms;

if (args is ["--lab5"]) { await Lab5Checks.Run(); return; }

// Khởi tạo form trên luồng STA, không mở cửa sổ hay gửi lệnh ghi dữ liệu.
Exception? uiFailure = null;
var ui = new Thread(() =>
{
    try
    {
        SessionManager.CurrentRole = "Admin";
        using var login = new FormLogin();
        using var shell = new FormMainShell("Lab 4");
        using var categories = new FormCategoryManagement();
        using var products = new FormProductManagement();
        using var customers = new FormCustomerManagement();
        using var users = new FormUserManagement();
        using var report = new FormQuickReport();
        using var pos = new FormPOS();
        var add = typeof(FormPOS).GetMethod("AddToCart", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var product = new MiniSupermarket.WinForms.ProductDto
        {
            ProductId = 1, ProductName = "Test", Price = 15000, StockQuantity = 2
        };
        for (int n = 0; n < 2; n++)
            if (!(bool)add.Invoke(pos, [product, 1])!) throw new Exception("Cart add");
        var cart = (List<CartItemDto>)typeof(FormPOS).GetField("_cart",
            BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(pos)!;
        if (cart.Single().Quantity != 2 || cart.Single().SubTotal != 30000)
            throw new Exception("Cart quantity or total");
        pos.Controls.Find("txtCash", true).Single().Text = "50000";
        if (!pos.Controls.Find("lblChangeAmount", true).Single().Text.StartsWith("20.000"))
            throw new Exception("Change");
        pos.Controls.Find("txtCash", true).Single().Text = "10000";
        if (!pos.Controls.Find("lblChangeAmount", true).Single().Text.StartsWith("Thiếu"))
            throw new Exception("Insufficient cash");
        WorkspaceChecks.Run(shell, pos, categories, products, customers, report, users);
        SessionManager.CurrentRole = "Cashier";
        using var orders = new FormOrderManagement();
        using var scanner = new FormReceiptScanner();
        using var scanHost = new Panel { BindingContext = new BindingContext(), Size = new Size(950, 550) };
        scanHost.Controls.Add(scanner.Controls.OfType<TableLayoutPanel>().Single());
        scanHost.CreateControl();
        var field = (TextBox)scanHost.Controls.Find("txtReceiptBarcode", true).Single();
        var matches = (DataGridView)scanHost.Controls.Find("dgvReceiptMatches", true).Single();
        var print = scanHost.Controls.Find("btnReprint", true).Single();
        var show = scanner.GetType().GetMethod("ShowMatches", BindingFlags.NonPublic | BindingFlags.Instance)!;
        field.Text = "HD00000000??";
        show.Invoke(scanner, [field.Text, new List<OrderDto> { new() { OrderId = 14 }, new() { OrderId = 25 },
            new() { OrderId = 110 } }]);
        if (!matches.Visible || matches.Rows.Count != 2 || print.Enabled || matches.SelectedRows.Count != 0 ||
            matches.Rows[0].Cells["OrderId"].FormattedValue.ToString() != "HD0000000014")
            throw new Exception("Receipt candidates");
        field.Text = "HD??????0014";
        if (matches.Visible || matches.Rows.Count != 0 || print.Enabled)
            throw new Exception("Stale receipt candidates");
        show.Invoke(scanner, [field.Text, new List<OrderDto> { new() { OrderId = 14 } }]);
        if (matches.Rows.Count != 1 || print.Enabled) throw new Exception("Manual selection required");
        scanner.Controls.Add(scanHost.Controls.OfType<TableLayoutPanel>().Single());
        Console.WriteLine("Receipt candidate grid and print guard OK");
        using var cashierShell = new FormMainShell("Cashier");
        if (scanner.Controls.Find("txtReceiptBarcode", true).Length != 1 ||
            orders.Controls.Find("txtReceiptBarcode", true).Length != 0 ||
            cashierShell.Controls.Find("btnScanReceipt", true).Length != 1 ||
            cashierShell.Controls.Find("btnOrders", true).Length != 1)
            throw new Exception("Separate receipt pages");
        if (orders.Controls.Find("btnReprint", true).Length != 1)
            throw new Exception("Reprint control");
    }
    catch (Exception ex)
    {
        uiFailure = ex;
    }
    finally
    {
        SessionManager.Clear();
    }
});
ui.SetApartmentState(ApartmentState.STA);
ui.Start();
ui.Join();
if (uiFailure != null) throw new Exception("WinForms", uiFailure);
Console.WriteLine("10 forms, cart, totals and change OK");

var allowed = typeof(FormMainShell).GetMethod("Allowed", BindingFlags.NonPublic | BindingFlags.Static)!;
string[] pages = ["POS", "Category", "Product", "Customer", "Reports", "UserManage"];
foreach (var (role, expected) in new Dictionary<string, string[]>
{
    ["Admin"] = pages, ["Cashier"] = ["POS", "Customer", "Orders", "ScanReceipt"],
    ["Warehouse"] = ["Category", "Product"], ["Unknown"] = []
})
{
    foreach (var page in pages.Concat(["Unknown", "Orders", "ScanReceipt", "Statistics"]))
        if ((bool)allowed.Invoke(null, [role, page])! != expected.Contains(page))
            throw new Exception($"{role} / {page}");
    Console.WriteLine($"{role} OK");
}

var action = typeof(OrdersController).GetMethod(nameof(OrdersController.QuickReport))!;
if (action.GetCustomAttribute<AuthorizeAttribute>()?.Roles != "Admin")
    throw new Exception("QuickReport requires Admin");
SessionManager.CurrentRole = "Admin";
SessionManager.JwtToken = "test";
SessionManager.Clear();
if (SessionManager.CurrentRole != "" || SessionManager.JwtToken != "") throw new Exception("Logout");
Console.WriteLine("Report authorization and session cleanup OK");

// Dùng chính sách ASP.NET Core thực tế, kết hợp cả controller và action.
using var services = new ServiceCollection().AddLogging().AddAuthorizationCore().BuildServiceProvider();
var authorization = services.GetRequiredService<IAuthorizationService>();
var provider = services.GetRequiredService<IAuthorizationPolicyProvider>();
var checks = new (Type Controller, string Action, string[] Roles)[]
{
    (typeof(ProductsController), "GetByBarcode", ["Admin", "Cashier", "Warehouse"]),
    (typeof(ProductsController), "Create", ["Admin", "Warehouse"]),
    (typeof(ProductsController), "Update", ["Admin", "Warehouse"]),
    (typeof(ProductsController), "Delete", ["Admin", "Warehouse"]),
    (typeof(CategoriesController), "GetAll", ["Admin", "Cashier", "Warehouse"]),
    (typeof(CustomersController), "GetAll", ["Admin", "Cashier"]),
    (typeof(OrdersController), "Create", ["Admin", "Cashier"]),
    (typeof(OrdersController), "QuickReport", ["Admin"]),
    (typeof(OrdersController), "FilterByDate", ["Admin", "Cashier"]),
    (typeof(OrdersController), "GetAll", ["Admin", "Cashier"]),
    (typeof(OrdersController), "GetById", ["Admin", "Cashier"]),
    (typeof(OrdersController), "GetDetails", ["Admin", "Cashier"]),
    (typeof(OrdersController), "Search", ["Admin", "Cashier"]),
    (typeof(OrdersController), "CancelOrder", ["Admin"]),
    (typeof(OrdersController), "GetStatistics", ["Admin"]),
    (typeof(UsersController), "GetAll", ["Admin"]),
    (typeof(UsersController), "Create", ["Admin"]),
    (typeof(UsersController), "LockUser", ["Admin"]),
    (typeof(UsersController), "UnlockUser", ["Admin"]),
    (typeof(UsersController), "ResetPassword", ["Admin"])
};
foreach (var (controller, method, roles) in checks)
{
    var attributes = controller.GetCustomAttributes<AuthorizeAttribute>()
        .Concat(controller.GetMethod(method)!.GetCustomAttributes<AuthorizeAttribute>());
    var policy = await AuthorizationPolicy.CombineAsync(provider, attributes);
    foreach (var role in new[] { "Admin", "Cashier", "Warehouse", "" })
    {
        var identity = role == "" ? new ClaimsIdentity() :
            new ClaimsIdentity([new Claim(ClaimTypes.Role, role)], "Lab4");
        var result = await authorization.AuthorizeAsync(new ClaimsPrincipal(identity), null, policy!);
        if (result.Succeeded != roles.Contains(role))
            throw new Exception($"{controller.Name}.{method} / {role}");
    }
}
Console.WriteLine($"{checks.Length * 4} authorization checks OK");

// Kiểm tra mã vạch với bộ giải mã Code 128 độc lập với thao tác nhập bàn phím.
var printer = typeof(FormPOS).Assembly.GetType("MiniSupermarket.WinForms.ReceiptPrinter")!;
const BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
foreach (int id in new[] { 1, 12345, int.MaxValue })
{
    var code = (string)printer.GetMethod("Encode", flags)!.Invoke(null, [id])!;
    var bars = (ZXing.Common.BitMatrix)printer.GetMethod("Barcode", flags)!.Invoke(null, [code])!;
    var scanned = new ZXing.OneD.Code128Reader().decodeRow(0, bars.getRow(0, null), null);
    object?[] data = [scanned?.Text, 0];
    var parse = printer.GetMethod("TryParse", flags)!;
    if (scanned?.Text != code || !(bool)parse.Invoke(null, data)! || (int)data[1]! != id ||
        (bool)parse.Invoke(null, [code[..^1], 0])!)
        throw new Exception("Code 128");
}
Console.WriteLine("Code 128 round trip and truncated input OK");

bool Matches(string pattern, int id) =>
    (bool)printer.GetMethod("Matches", flags)!.Invoke(null, [pattern, id])!;
if (!Matches("HD00000000??", 14) || !Matches("HD00000000??", 99) ||
    Matches("HD00000000??", 100) || !Matches("HD??????0014", 10014) ||
    Matches("HD??????0014", 15) || !Matches("HD0000000?14", 314) ||
    Matches("HD00000000", 14) || Matches("HD??????????", 14) || Matches("HD00000000*4", 14))
    throw new Exception("Partial barcode");
Console.WriteLine("Partial barcode matching OK");

if (args.Length == 1)
{
    var options = new DbContextOptionsBuilder<SupermarketDbContext>()
        .UseSqlServer(@"Server=localhost\SQLEXPRESS;Database=DaLatFarmDbV2;Trusted_Connection=True;TrustServerCertificate=True;ApplicationIntent=ReadOnly").Options;
    using var db = new SupermarketDbContext(options);
    var product = await db.Products.AsNoTracking().OrderBy(p => p.ProductId).FirstAsync();
    var products = new ProductsController(db);
    var lookup = (OkObjectResult)await products.GetByBarcode(product.Barcode);
    var item = JsonSerializer.Deserialize<MiniSupermarket.WinForms.ProductDto>(
        JsonSerializer.Serialize(lookup.Value))!;
    if (item.ProductId != product.ProductId || item.Price != product.Price ||
        item.StockQuantity != product.StockQuantity ||
        await products.GetByBarcode(Guid.NewGuid().ToString("N")) is not NotFoundObjectResult)
        throw new Exception("Barcode lookup");
    Console.WriteLine("Barcode + POS DTO OK");
    var controller = new OrdersController(db, NullLogger<OrdersController>.Instance);
    var sample = await db.Orders.AsNoTracking().FirstAsync();
    void Cashier(int userId)
    {
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([
                    new Claim(ClaimTypes.Role, "Cashier"),
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString())], "Lab4"))
            }
        };
    }
    Cashier(sample.UserId);
    if (await controller.GetById(sample.OrderId) is not OkObjectResult ||
        await controller.GetDetails(sample.OrderId) is not OkObjectResult)
        throw new Exception("Own order");
    Cashier(sample.UserId == 1 ? 2 : 1);
    if (await controller.GetById(sample.OrderId) is not NotFoundObjectResult ||
        await controller.GetDetails(sample.OrderId) is not NotFoundObjectResult)
        throw new Exception("Order visibility");
    foreach (var response in new[] { await controller.GetAll(), await controller.Search(sample.OrderId.ToString()),
        await controller.FilterByDate(sample.OrderDate, sample.OrderDate) })
    {
        var rows = (IEnumerable<OrderResponseDto>)((OkObjectResult)response).Value!;
        if (rows.Any(o => o.UserId == sample.UserId)) throw new Exception("Order filter");
    }
    Console.WriteLine("Cashier receipt isolation OK");
    var result = (OkObjectResult)await controller.QuickReport(DateTime.ParseExact(args[0], "yyyy-MM-dd", null));
    Console.WriteLine(JsonSerializer.Serialize(result.Value));
}
