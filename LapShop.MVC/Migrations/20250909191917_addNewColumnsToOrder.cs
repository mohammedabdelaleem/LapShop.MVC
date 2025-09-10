using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapShop.MVC.Migrations
{
    /// <inheritdoc />
    public partial class addNewColumnsToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "TbSalesInvoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderStatus",
                table: "TbSalesInvoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentDate",
                table: "TbSalesInvoices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "PaymentIntentId",
                table: "TbSalesInvoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentStatus",
                table: "TbSalesInvoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SessionId",
                table: "TbSalesInvoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrackingNumber",
                table: "TbSalesInvoices",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "OrderStatus",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "PaymentDate",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "PaymentIntentId",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "TrackingNumber",
                table: "TbSalesInvoices");
        }
    }
}
