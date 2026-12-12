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

        // Khai báo các bảng trong SQL Server
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Dữ liệu mẫu nhóm hàng Đà Lạt Farm
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Rau ăn lá",
                    Description = "Xà lách, cải thìa, cải ngọt, rau bina"
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Rau củ",
                    Description = "Cà rốt, khoai tây, củ dền, củ cải trắng"
                },
                new Category
                {
                    CategoryId = 3,
                    CategoryName = "Trái cây Đà Lạt",
                    Description = "Dâu tây, bơ, hồng, chanh dây"
                },
                new Category
                {
                    CategoryId = 4,
                    CategoryName = "Nấm tươi",
                    Description = "Nấm kim châm, nấm đùi gà, nấm bào ngư"
                },
                new Category
                {
                    CategoryId = 5,
                    CategoryName = "Rau gia vị",
                    Description = "Hành lá, ngò rí, húng quế, bạc hà"
                }
            );

            // Cấu hình mặc định cho bảng Customers
            modelBuilder.Entity<Customer>()
                .Property(c => c.RewardPoints)
                .HasDefaultValue(0);

            modelBuilder.Entity<Customer>()
                .Property(c => c.MembershipRank)
                .HasDefaultValue("Chuẩn");

            // Dữ liệu mẫu khách hàng Đà Lạt Farm
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    CustomerId = 1,
                    CustomerName = "Nguyễn Văn A",
                    PhoneNumber = "0901122334",
                    Address = "Phường 1, Đà Lạt",
                    MembershipRank = "Vàng",
                    RewardPoints = 150
                },
                new Customer
                {
                    CustomerId = 2,
                    CustomerName = "Trần Thị B",
                    PhoneNumber = "0918877665",
                    Address = "Phường 2, Đà Lạt",
                    MembershipRank = "Bạc",
                    RewardPoints = 50
                },
                new Customer
                {
                    CustomerId = 3,
                    CustomerName = "Lê Văn C",
                    PhoneNumber = "0983344556",
                    Address = "Phường 3, Đà Lạt",
                    MembershipRank = "Chuẩn",
                    RewardPoints = 10
                }
            );
        }
    }
}