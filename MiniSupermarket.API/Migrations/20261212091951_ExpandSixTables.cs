using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class ExpandSixTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Rau mầm", "Rau mầm cải xanh, rau mầm củ cải" },
                    { 7, "Bắp cải và súp lơ", "Bắp cải trắng, bắp cải tím, súp lơ" },
                    { 8, "Cà chua và ớt chuông", "Cà chua bi, cà chua đỏ, ớt chuông" },
                    { 9, "Bí và dưa", "Bí đỏ, bí xanh, bí ngòi, dưa leo" },
                    { 10, "Đậu tươi", "Đậu cô ve, đậu Hà Lan, đậu đũa" },
                    { 11, "Trái cây nhập khẩu", "Táo, lê, nho, kiwi" },
                    { 12, "Rau củ sơ chế", "Rau củ rửa sạch và cắt sẵn" },
                    { 13, "Salad và rau trộn", "Salad rau xanh, salad trái cây" },
                    { 14, "Nông sản sấy khô", "Khoai lang sấy, mít sấy, dâu tây sấy" },
                    { 15, "Đặc sản Đà Lạt", "Trà atiso, mứt dâu, mật ong" }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "25 Nguyễn Văn Trỗi, Phường 1, TP. Đà Lạt, Lâm Đồng");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "48 Phan Đình Phùng, Phường 2, TP. Đà Lạt, Lâm Đồng");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "16 Đặng Thái Thân, Phường 3, TP. Đà Lạt, Lâm Đồng");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "32 Bùi Thị Xuân, Phường 2, TP. Đà Lạt, Lâm Đồng", "Phạm Minh Anh", "Bạc", "0901234567", 100 },
                    { 5, "56 Hai Bà Trưng, Phường 6, TP. Đà Lạt, Lâm Đồng", "Nguyễn Hoàng Minh", "Vàng", "0909876543", 200 },
                    { 6, "18 Hoàng Văn Thụ, Phường 4, TP. Đà Lạt, Lâm Đồng", "Võ Thị Thanh Trúc", "Vàng", "0931000006", 320 },
                    { 7, "72 Trần Phú, Phường 4, TP. Đà Lạt, Lâm Đồng", "Đặng Quốc Bảo", "Bạch Kim", "0931000007", 600 },
                    { 8, "45 Nguyễn Công Trứ, Phường 8, TP. Đà Lạt, Lâm Đồng", "Bùi Ngọc Hân", "Bạc", "0931000008", 80 },
                    { 9, "21 Phù Đổng Thiên Vương, Phường 8, TP. Đà Lạt, Lâm Đồng", "Phan Gia Huy", "Chuẩn", "0931000009", 30 },
                    { 10, "36 Yersin, Phường 10, TP. Đà Lạt, Lâm Đồng", "Hoàng Thị Mai", "Vàng", "0931000010", 180 },
                    { 11, "14 Hùng Vương, Phường 9, TP. Đà Lạt, Lâm Đồng", "Trương Minh Khang", "Bạch Kim", "0931000011", 750 },
                    { 12, "62 Chi Lăng, Phường 9, TP. Đà Lạt, Lâm Đồng", "Đỗ Phương Linh", "Bạc", "0931000012", 65 },
                    { 13, "28 Trần Quý Cáp, Phường 10, TP. Đà Lạt, Lâm Đồng", "Ngô Thành Đạt", "Chuẩn", "0931000013", 15 },
                    { 14, "19 Nguyễn Đình Chiểu, Phường 9, TP. Đà Lạt, Lâm Đồng", "Dương Khánh Vy", "Vàng", "0931000014", 250 },
                    { 15, "51 Vạn Hạnh, Phường 8, TP. Đà Lạt, Lâm Đồng", "Lý Tuấn Kiệt", "Bạch Kim", "0931000015", 1000 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "DLF000001", 1, 25000m, "Xà lách thủy canh 500g", 100 },
                    { 2, "DLF000002", 2, 35000m, "Cà rốt Đà Lạt 1kg", 120 },
                    { 3, "DLF000003", 3, 95000m, "Dâu tây Đà Lạt 500g", 80 },
                    { 4, "DLF000004", 4, 45000m, "Nấm đùi gà 300g", 60 },
                    { 5, "DLF000005", 5, 12000m, "Hành lá 200g", 100 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Minh Quân", true, null, "Admin", "admin" },
                    { 2, "Trần Hoàng Nam", true, null, "Cashier", "cashier" },
                    { 3, "Lê Thị Bảo Ngọc", true, null, "Cashier", "cashier03" },
                    { 4, "Phạm Thanh Tâm", true, null, "Cashier", "cashier04" },
                    { 5, "Võ Minh Đức", true, null, "Cashier", "cashier05" },
                    { 6, "Đặng Thùy Dương", true, null, "Cashier", "cashier06" },
                    { 7, "Bùi Quốc Hưng", true, null, "Cashier", "cashier07" },
                    { 8, "Phan Ngọc Mai", true, null, "Cashier", "cashier08" },
                    { 9, "Hoàng Anh Tuấn", true, null, "Cashier", "cashier09" },
                    { 10, "Trương Khánh Linh", true, null, "Cashier", "cashier10" },
                    { 11, "Đỗ Gia Bảo", true, null, "Cashier", "cashier11" },
                    { 12, "Ngô Thanh Hằng", true, null, "Cashier", "cashier12" },
                    { 13, "Dương Minh Phúc", true, null, "Cashier", "cashier13" },
                    { 14, "Lý Bảo Trân", true, null, "Cashier", "cashier14" },
                    { 15, "Hồ Quốc Khánh", true, null, "Cashier", "cashier15" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 75000m, 3 },
                    { 2, 2, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 140000m, 4 },
                    { 3, 3, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 190000m, 5 },
                    { 4, 4, new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 135000m, 6 },
                    { 5, 5, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 48000m, 7 },
                    { 6, 6, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 40000m, 8 },
                    { 7, 7, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 114000m, 9 },
                    { 8, 8, new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 128000m, 10 },
                    { 9, 9, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 56000m, 11 },
                    { 10, 10, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 90000m, 12 },
                    { 11, 11, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 580000m, 13 },
                    { 12, 12, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 80000m, 14 },
                    { 13, 13, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 135000m, 15 },
                    { 14, 14, new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 220000m, 2 },
                    { 15, 15, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã thanh toán", 170000m, 3 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 6, "DLF000006", 6, 20000m, "Rau mầm cải xanh 200g", 70 },
                    { 7, "DLF000007", 7, 38000m, "Súp lơ xanh 500g", 90 },
                    { 8, "DLF000008", 8, 32000m, "Cà chua bi 500g", 110 },
                    { 9, "DLF000009", 9, 28000m, "Bí ngòi Đà Lạt 500g", 85 },
                    { 10, "DLF000010", 10, 30000m, "Đậu cô ve 500g", 100 },
                    { 11, "DLF000011", 11, 145000m, "Táo Envy 1kg", 50 },
                    { 12, "DLF000012", 12, 40000m, "Rau củ sơ chế 500g", 60 },
                    { 13, "DLF000013", 13, 45000m, "Salad rau xanh 300g", 55 },
                    { 14, "DLF000014", 14, 55000m, "Khoai lang sấy 250g", 75 },
                    { 15, "DLF000015", 15, 85000m, "Trà atiso Đà Lạt 100g", 90 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "SubTotal", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 3, 75000m, 25000m },
                    { 2, 2, 2, 4, 140000m, 35000m },
                    { 3, 3, 3, 2, 190000m, 95000m },
                    { 4, 4, 4, 3, 135000m, 45000m },
                    { 5, 5, 5, 4, 48000m, 12000m },
                    { 6, 6, 6, 2, 40000m, 20000m },
                    { 7, 7, 7, 3, 114000m, 38000m },
                    { 8, 8, 8, 4, 128000m, 32000m },
                    { 9, 9, 9, 2, 56000m, 28000m },
                    { 10, 10, 10, 3, 90000m, 30000m },
                    { 11, 11, 11, 4, 580000m, 145000m },
                    { 12, 12, 12, 2, 80000m, 40000m },
                    { 13, 13, 13, 3, 135000m, 45000m },
                    { 14, 14, 14, 4, 220000m, 55000m },
                    { 15, 15, 15, 2, 170000m, 85000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Products_Barcode",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "Phường 1, Đà Lạt");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "Phường 2, Đà Lạt");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "Phường 3, Đà Lạt");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
