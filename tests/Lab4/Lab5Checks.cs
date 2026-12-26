using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MiniSupermarket.API.Controllers;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

internal static class Lab5Checks
{
    public static async Task Run()
    {
        string name = "DlfLab5Test_" + Guid.NewGuid().ToString("N");
        string cs = $@"Server=localhost\SQLEXPRESS;Database={name};Integrated Security=True;TrustServerCertificate=True";
        var config = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string,string?> { ["ConnectionStrings:DefaultConnection"] = cs }).Build();
        await using var db = new SupermarketDbContext(new DbContextOptionsBuilder<SupermarketDbContext>()
            .UseSqlServer(cs).Options);
        var server = db.GetService<Microsoft.EntityFrameworkCore.Storage.IRelationalDatabaseCreator>();
        await server.CreateAsync();
        try
        {
            await db.Database.MigrateAsync();
            var products = new AdoProductController(config);
            var reports = new ReportsController(config);
            static T Value<T>(IActionResult action) => (T)((OkObjectResult)action).Value!;
            static void Check(bool ok, string test)
            {
                if (!ok) throw new Exception(test);
                Console.WriteLine("PASS " + test);
            }
            var p = Value<ProductLookupDto>(await products.GetProductByBarcode("DLF000001"));
            var timer = System.Diagnostics.Stopwatch.StartNew();
            for (int i=0; i<10; i++) Value<ProductLookupDto>(await products.GetProductByBarcode(p.Barcode));
            Console.WriteLine($"Warm lookup: {timer.Elapsed.TotalMilliseconds/10:F2} ms (mean)");
            Check(p.ProductId == 1 && await products.GetProductByBarcode("missing") is NotFoundObjectResult, "barcode");
            Check(products.DisconnectedCache() is OkObjectResult && products.CategoryCounts() is OkObjectResult &&
                await products.FilterStock() is OkObjectResult, "cache, categories, stock");
            var tx = new OrderTransactions(config, NullLogger<OrderTransactions>.Instance);
            CheckoutController As(int user) => new(tx)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new Claim[] {
                        new(ClaimTypes.NameIdentifier, user.ToString()), new(ClaimTypes.Role, user==1?"Admin":"Cashier")
                    }, "test"))
                }}
            };
            async Task<(int,int,int,int)> State() => (await db.Orders.CountAsync(), await db.OrderDetails.CountAsync(),
                await db.Products.Where(x=>x.ProductId==1).Select(x=>x.StockQuantity).SingleAsync(),
                await db.Customers.Where(x=>x.CustomerId==1).Select(x=>x.RewardPoints).SingleAsync());
            var before = await State();
            var cart = new CheckoutRequestDto { CustomerId=1, Items=[new() { ProductId=1, Quantity=2, UnitPrice=p.Price }] };
            cart.Items.Add(new() { ProductId=2, Quantity=int.MaxValue });
            var failure = await As(2).Checkout(cart);
            Check(failure is ObjectResult { StatusCode:400 } && before == await State(), "second item rollback");
            cart.Items.RemoveAt(1);
            var sale = Value<CheckoutResult>(await As(2).Checkout(cart));
            Check(sale.TotalAmount==50000 && sale.RewardPointsAdded==5 &&
                await State()==(before.Item1+1,before.Item2+1,before.Item3-2,before.Item4+5), "commit");
            Check(await As(2).Cancel(sale.OrderId) is ForbidResult, "cashier cannot cancel");
            Check(await As(1).Cancel(sale.OrderId) is OkObjectResult && await State()==before &&
                await As(1).Cancel(sale.OrderId) is ObjectResult { StatusCode:404 } && await State()==before, "cancel once");
            cart.CustomerId=0;
            var guest=Value<CheckoutResult>(await As(2).Checkout(cart));
            Check(guest.RewardPointsAdded==0 && await tx.Cancel(As(1).User,guest.OrderId,false) is OkObjectResult &&
                await db.Orders.AnyAsync(o=>o.OrderId==guest.OrderId && o.Status=="Đã hủy"), "guest and legacy cancellation");
            Check(Value<List<TopProductDto>>(await reports.TopSelling()).Count==5, "top 5");
            await db.Orders.ExecuteUpdateAsync(s=>s.SetProperty(o=>o.Status,"Đã hủy"));
            cart.CustomerId=1;
            for(int i=0;i<15;i++) Value<CheckoutResult>(await As(2+i%5).Checkout(cart));
            var today=DateTime.UtcNow.AddHours(7).Date;
            var rows=Value<List<CashierRevenueDto>>(await reports.ByCashier());
            Check(rows.Count==5 && rows.All(r=>r.TotalOrders==3 && r.TotalRevenue==150000 && r.TotalPointsAwarded==15)
                && rows.SequenceEqual(Value<List<CashierRevenueDto>>(await reports.ByDateRange(today,today))), "15 orders / 5 cashiers");
        }
        finally
        {
            if (db.Database.GetDbConnection().Database == name) await server.DeleteAsync();
        }
    }
}
