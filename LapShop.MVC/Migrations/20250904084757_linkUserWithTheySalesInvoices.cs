using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapShop.MVC.Migrations
{
    /// <inheritdoc />
    public partial class linkUserWithTheySalesInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "TbSalesInvoices",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesInvoices_UserId",
                table: "TbSalesInvoices",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbSalesInvoices_AspNetUsers_UserId",
                table: "TbSalesInvoices",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbSalesInvoices_AspNetUsers_UserId",
                table: "TbSalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesInvoices_UserId",
                table: "TbSalesInvoices");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "TbSalesInvoices",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
