using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Le_Thi_Phuong_Uyen.Migrations
{
    /// <inheritdoc />
    public partial class ThemCotGiaVaoOrderDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "OrderDetail",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "OrderDetail");
        }
    }
}
