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
Console.WriteLine("8 forms, cart, totals and change OK");

var allowed = typeof(FormMainShell).GetMethod("Allowed", BindingFlags.NonPublic | BindingFlags.Static)!;
string[] pages = ["POS", "Category", "Product", "Customer", "Reports", "UserManage"];
foreach (var (role, expected) in new Dictionary<string, string[]>
{
    ["Admin"] = pages, ["Cashier"] = ["POS", "Customer"],
    ["Warehouse"] = ["Category", "Product"], ["Unknown"] = []
})
{
    foreach (var page in pages.Concat(["Unknown", "Orders", "Statistics"]))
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
    (typeof(OrdersController), "FilterByDate", ["Admin"]),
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
    var result = (OkObjectResult)await controller.QuickReport(DateTime.ParseExact(args[0], "yyyy-MM-dd", null));
    Console.WriteLine(JsonSerializer.Serialize(result.Value));
}
