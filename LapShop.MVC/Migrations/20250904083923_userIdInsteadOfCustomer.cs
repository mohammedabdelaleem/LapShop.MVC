using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapShop.MVC.Migrations
{
    /// <inheritdoc />
    public partial class userIdInsteadOfCustomer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbBusinessInfo_TbCustomers_CutomerId",
                table: "TbBusinessInfo");

            migrationBuilder.DropTable(
                name: "TbCustomerItems");

            migrationBuilder.DropTable(
                name: "TbCustomers");

            migrationBuilder.DropIndex(
                name: "IX_TbBusinessInfo_CutomerId",
                table: "TbBusinessInfo");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "CutomerId",
                table: "TbBusinessInfo");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "TbSalesInvoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "TbBusinessInfo",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TbItemItemId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01978f6e-267c-7c96-b179-d2e08d73f69b",
                column: "TbItemItemId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_TbBusinessInfo_UserId",
                table: "TbBusinessInfo",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TbItemItemId",
                table: "AspNetUsers",
                column: "TbItemItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_TbItems_TbItemItemId",
                table: "AspNetUsers",
                column: "TbItemItemId",
                principalTable: "TbItems",
                principalColumn: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbBusinessInfo_AspNetUsers_UserId",
                table: "TbBusinessInfo",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_TbItems_TbItemItemId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_TbBusinessInfo_AspNetUsers_UserId",
                table: "TbBusinessInfo");

            migrationBuilder.DropIndex(
                name: "IX_TbBusinessInfo_UserId",
                table: "TbBusinessInfo");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TbItemItemId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TbBusinessInfo");

            migrationBuilder.DropColumn(
                name: "TbItemItemId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "TbSalesInvoices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CutomerId",
                table: "TbBusinessInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TbCustomers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbCustomers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "TbCustomerItems",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbCustomerItems", x => new { x.ItemId, x.CustomerId });
                    table.ForeignKey(
                        name: "FK_TbCustomerItems_TbCustomers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "TbCustomers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbCustomerItems_TbItems_ItemId",
                        column: x => x.ItemId,
                        principalTable: "TbItems",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbBusinessInfo_CutomerId",
                table: "TbBusinessInfo",
                column: "CutomerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerItems_CustomerId",
                table: "TbCustomerItems",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbBusinessInfo_TbCustomers_CutomerId",
                table: "TbBusinessInfo",
                column: "CutomerId",
                principalTable: "TbCustomers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
