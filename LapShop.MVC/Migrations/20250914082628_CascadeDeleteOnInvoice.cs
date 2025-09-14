using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapShop.MVC.Migrations
{
	/// <inheritdoc />
	public partial class CascadeDeleteOnInvoice : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			// Drop old FK
			migrationBuilder.DropForeignKey(
				name: "FK_TbSalesInvoiceItems_TbSalesInvoices",
				table: "TbSalesInvoiceItems");

			// Add new FK with cascade delete
			migrationBuilder.AddForeignKey(
				name: "FK_TbSalesInvoiceItems_TbSalesInvoices",
				table: "TbSalesInvoiceItems",
				column: "InvoiceId",
				principalTable: "TbSalesInvoices",
				principalColumn: "Id",
				onDelete: ReferentialAction.Cascade);
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			// Drop cascade FK
			migrationBuilder.DropForeignKey(
				name: "FK_TbSalesInvoiceItems_TbSalesInvoices",
				table: "TbSalesInvoiceItems");

			// Re-add FK with restrict (default behavior)
			migrationBuilder.AddForeignKey(
				name: "FK_TbSalesInvoiceItems_TbSalesInvoices",
				table: "TbSalesInvoiceItems",
				column: "InvoiceId",
				principalTable: "TbSalesInvoices",
				principalColumn: "Id",
				onDelete: ReferentialAction.Restrict);
		}
	}
}
