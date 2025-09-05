using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapShop.MVC.Migrations
{
    /// <inheritdoc />
    public partial class convertEntityIdIntoId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_TbItems_TbItemItemId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "TbSuppliers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "SliderId",
                table: "TbSlider",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "InvoiceId",
                table: "TbSalesInvoices",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "InvoiceItemId",
                table: "TbSalesInvoiceItems",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "InvoiceId",
                table: "TbPurchaseInvoices",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "InvoiceItemId",
                table: "TbPurchaseInvoiceItems",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "OsId",
                table: "TbOs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ItemTypeId",
                table: "TbItemTypes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "TbItems",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ImageId",
                table: "TbItemImages",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ItemDiscountId",
                table: "TbItemDiscount",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "TbCategories",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CashTransactionId",
                table: "TbCashTransacion",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "BusinessInfoId",
                table: "TbBusinessInfo",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "TbItemItemId",
                table: "AspNetUsers",
                newName: "TbItemId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_TbItemItemId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_TbItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_TbItems_TbItemId",
                table: "AspNetUsers",
                column: "TbItemId",
                principalTable: "TbItems",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_TbItems_TbItemId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbSuppliers",
                newName: "SupplierId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbSlider",
                newName: "SliderId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbSalesInvoices",
                newName: "InvoiceId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbSalesInvoiceItems",
                newName: "InvoiceItemId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbPurchaseInvoices",
                newName: "InvoiceId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbPurchaseInvoiceItems",
                newName: "InvoiceItemId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbOs",
                newName: "OsId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbItemTypes",
                newName: "ItemTypeId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbItems",
                newName: "ItemId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbItemImages",
                newName: "ImageId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbItemDiscount",
                newName: "ItemDiscountId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbCategories",
                newName: "CategoryId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbCashTransacion",
                newName: "CashTransactionId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TbBusinessInfo",
                newName: "BusinessInfoId");

            migrationBuilder.RenameColumn(
                name: "TbItemId",
                table: "AspNetUsers",
                newName: "TbItemItemId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_TbItemId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_TbItemItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_TbItems_TbItemItemId",
                table: "AspNetUsers",
                column: "TbItemItemId",
                principalTable: "TbItems",
                principalColumn: "ItemId");
        }
    }
}
