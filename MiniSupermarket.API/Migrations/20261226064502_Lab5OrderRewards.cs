using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class Lab5OrderRewards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RewardPoints",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            using var stream = typeof(Lab5OrderRewards).Assembly.GetManifestResourceStream(
                "MiniSupermarket.API.Sql.Lab5Reports.sql")!;
            using var reader = new System.IO.StreamReader(stream);
            foreach (var batch in reader.ReadToEnd().ReplaceLineEndings("\n").Split("\nGO\n"))
                migrationBuilder.Sql(batch);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByCashier, dbo.sp_GetRevenueByDateRange, dbo.sp_GetTop5SellingProducts;");
            migrationBuilder.DropColumn(
                name: "RewardPoints",
                table: "Orders");
        }
    }
}
