using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(
            DbContextOptions<SupermarketDbContext> options)
            : base(options)
        {
        }

        // Khai báo 6 bảng trong SQL Server
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==========================================
            // CẤU HÌNH CƠ SỞ DỮ LIỆU
            // ==========================================

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .Property(c => c.RewardPoints)
                .HasDefaultValue(0);

            modelBuilder.Entity<Customer>()
                .Property(c => c.MembershipRank)
                .HasDefaultValue("Chuẩn");

            // Quan hệ Categories - Products
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quan hệ Customers - Orders
            modelBuilder.Entity<Order>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quan hệ Users - Orders
            modelBuilder.Entity<Order>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quan hệ Orders - OrderDetails
            modelBuilder.Entity<OrderDetail>()
                .HasOne<Order>()
                .WithMany()
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Quan hệ Products - OrderDetails
            modelBuilder.Entity<OrderDetail>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================================
            // 1. DỮ LIỆU MẪU 15 NHÓM HÀNG
            // ==========================================

            var categories = new[]
            {
                ("Rau ăn lá", "Xà lách, cải thìa, cải ngọt, rau bina"),
                ("Rau củ", "Cà rốt, khoai tây, củ dền, củ cải trắng"),
                ("Trái cây Đà Lạt", "Dâu tây, bơ, hồng, chanh dây"),
                ("Nấm tươi", "Nấm kim châm, nấm đùi gà, nấm bào ngư"),
                ("Rau gia vị", "Hành lá, ngò rí, húng quế, bạc hà"),
                ("Rau mầm", "Rau mầm cải xanh, rau mầm củ cải"),
                ("Bắp cải và súp lơ", "Bắp cải trắng, bắp cải tím, súp lơ"),
                ("Cà chua và ớt chuông", "Cà chua bi, cà chua đỏ, ớt chuông"),
                ("Bí và dưa", "Bí đỏ, bí xanh, bí ngòi, dưa leo"),
                ("Đậu tươi", "Đậu cô ve, đậu Hà Lan, đậu đũa"),
                ("Trái cây nhập khẩu", "Táo, lê, nho, kiwi"),
                ("Rau củ sơ chế", "Rau củ rửa sạch và cắt sẵn"),
                ("Salad và rau trộn", "Salad rau xanh, salad trái cây"),
                ("Nông sản sấy khô", "Khoai lang sấy, mít sấy, dâu tây sấy"),
                ("Đặc sản Đà Lạt", "Trà atiso, mứt dâu, mật ong")
            };

            modelBuilder.Entity<Category>().HasData(
                categories.Select((c, i) => new Category
                {
                    CategoryId = i + 1,
                    CategoryName = c.Item1,
                    Description = c.Item2
                }).ToArray()
            );

            // ==========================================
            // 2. DỮ LIỆU MẪU 15 SẢN PHẨM
            // ==========================================

            var products = new[]
            {
                ("Xà lách thủy canh 500g", 25000m, 100),
                ("Cà rốt Đà Lạt 1kg", 35000m, 120),
                ("Dâu tây Đà Lạt 500g", 95000m, 80),
                ("Nấm đùi gà 300g", 45000m, 60),
                ("Hành lá 200g", 12000m, 100),
                ("Rau mầm cải xanh 200g", 20000m, 70),
                ("Súp lơ xanh 500g", 38000m, 90),
                ("Cà chua bi 500g", 32000m, 110),
                ("Bí ngòi Đà Lạt 500g", 28000m, 85),
                ("Đậu cô ve 500g", 30000m, 100),
                ("Táo Envy 1kg", 145000m, 0),
                ("Rau củ sơ chế 500g", 40000m, 60),
                ("Salad rau xanh 300g", 45000m, 55),
                ("Khoai lang sấy 250g", 55000m, 75),
                ("Trà atiso Đà Lạt 100g", 85000m, 90)
            };

            modelBuilder.Entity<Product>().HasData(
                products.Select((p, i) => new Product
                {
                    ProductId = i + 1,
                    Barcode = $"DLF{i + 1:D6}",
                    ProductName = p.Item1,
                    Price = p.Item2,
                    StockQuantity = p.Item3,
                    CategoryId = i + 1
                }).ToArray()
            );

            // ==========================================
            // 3. DỮ LIỆU MẪU 15 KHÁCH HÀNG
            // ==========================================

            var customers = new[]
            {
                ("Nguyễn Văn A", "0901122334",
                "25 Nguyễn Văn Trỗi, Phường 1, TP. Đà Lạt",
                150, "Vàng"),

                ("Trần Thị B", "0918877665",
                "48 Phan Đình Phùng, Phường 2, TP. Đà Lạt",
                50, "Bạc"),

                ("Lê Văn C", "0983344556",
                "16 Đặng Thái Thân, Phường 3, TP. Đà Lạt",
                10, "Chuẩn"),

                ("Phạm Minh Anh", "0901234567",
                "32 Bùi Thị Xuân, Phường 2, TP. Đà Lạt",
                100, "Bạc"),

                ("Nguyễn Hoàng Minh", "0909876543",
                "56 Hai Bà Trưng, Phường 6, TP. Đà Lạt",
                200, "Vàng"),

                ("Võ Thị Thanh Trúc", "0931000006",
                "18 Hoàng Văn Thụ, Phường 4, TP. Đà Lạt",
                320, "Vàng"),

                ("Đặng Quốc Bảo", "0931000007",
                "72 Trần Phú, Phường 4, TP. Đà Lạt",
                600, "Bạch Kim"),

                ("Bùi Ngọc Hân", "0931000008",
                "45 Nguyễn Công Trứ, Phường 8, TP. Đà Lạt",
                80, "Bạc"),

                ("Phan Gia Huy", "0931000009",
                "21 Phù Đổng Thiên Vương, Phường 8, TP. Đà Lạt",
                30, "Chuẩn"),

                ("Hoàng Thị Mai", "0931000010",
                "36 Yersin, Phường 10, TP. Đà Lạt",
                180, "Vàng"),

                ("Trương Minh Khang", "0931000011",
                "14 Hùng Vương, Phường 9, TP. Đà Lạt",
                750, "Bạch Kim"),

                ("Đỗ Phương Linh", "0931000012",
                "62 Chi Lăng, Phường 9, TP. Đà Lạt",
                65, "Bạc"),

                ("Ngô Thành Đạt", "0931000013",
                "28 Trần Quý Cáp, Phường 10, TP. Đà Lạt",
                15, "Chuẩn"),

                ("Dương Khánh Vy", "0931000014",
                "19 Nguyễn Đình Chiểu, Phường 9, TP. Đà Lạt",
                250, "Vàng"),

                ("Lý Tuấn Kiệt", "0931000015",
                "51 Vạn Hạnh, Phường 8, TP. Đà Lạt",
                1000, "Bạch Kim")
            };

            modelBuilder.Entity<Customer>().HasData(
                customers.Select((c, i) => new Customer
                {
                    CustomerId = i + 1,
                    CustomerName = c.Item1,
                    PhoneNumber = c.Item2,
                    Address = c.Item3 + ", Lâm Đồng",
                    RewardPoints = c.Item4,
                    MembershipRank = c.Item5
                }).ToArray()
            );

            // ==========================================
            // 4. DỮ LIỆU MẪU 15 NHÂN VIÊN
            // ==========================================

            var employees = new[]
            {
                "Nguyễn Minh Quân",
                "Trần Hoàng Nam",
                "Lê Thị Bảo Ngọc",
                "Phạm Thanh Tâm",
                "Võ Minh Đức",
                "Đặng Thùy Dương",
                "Bùi Quốc Hưng",
                "Phan Ngọc Mai",
                "Hoàng Anh Tuấn",
                "Trương Khánh Linh",
                "Đỗ Gia Bảo",
                "Ngô Thanh Hằng",
                "Dương Minh Phúc",
                "Lý Bảo Trân",
                "Hồ Quốc Khánh"
            };

            modelBuilder.Entity<User>().HasData(
                employees.Select((name, i) => new User
                {
                    UserId = i + 1,

                    Username = i == 0
                        ? "admin"
                        : i == 1
                            ? "cashier"
                            : $"cashier{i + 1:D2}",

                    FullName = name,
                    Role = i == 0 ? "Admin" : "Cashier",
                    IsActive = true,
                    PasswordHash = null
                }).ToArray()
            );

            // ==========================================
            // 5. DỮ LIỆU MẪU 15 HÓA ĐƠN
            // ==========================================

            for (int i = 1; i <= 15; i++)
            {
                int quantity = 2 + (i % 3);
                decimal unitPrice = products[i - 1].Item2;

                modelBuilder.Entity<Order>().HasData(
                    new Order
                    {
                        OrderId = i,
                        CustomerId = i,
                        UserId = (i % 14) + 2,

                        OrderDate = new DateTime(2026, 12, 1)
                            .AddDays((i - 1) % 10),

                        TotalAmount = quantity * unitPrice,
                        Status = "Đã thanh toán"
                    }
                );
            }

            // ==========================================
            // 6. DỮ LIỆU MẪU 15 CHI TIẾT HÓA ĐƠN
            // ==========================================

            for (int i = 1; i <= 15; i++)
            {
                int quantity = 2 + (i % 3);
                decimal unitPrice = products[i - 1].Item2;

                modelBuilder.Entity<OrderDetail>().HasData(
                    new OrderDetail
                    {
                        OrderDetailId = i,
                        OrderId = i,
                        ProductId = i,
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        SubTotal = quantity * unitPrice
                    }
                );
            }
        }
    }
}