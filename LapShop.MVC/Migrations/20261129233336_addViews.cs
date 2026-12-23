using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapShop.MVC.Migrations
{
    /// <inheritdoc />
    public partial class addViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. VwItems
            migrationBuilder.Sql("""
            CREATE VIEW VwItems AS
            SELECT
                i.Id,
                i.ItemName,
                i.PurchasePrice,
                i.SalesPrice,
                i.CategoryId,
                i.ImageName,
                i.CreatedDate,
                i.CreatedBy,
                i.CurrentState,
                i.UpdatedBy,
                i.UpdatedDate,
                i.Description,
                i.Gpu,
                i.HardDisk,
                i.ItemTypeId,
                i.Processor,
                i.RamSize,
                i.ScreenReslution,
                i.ScreenSize,
                i.Weight,
                i.OsId,
                c.CategoryName,
                ISNULL(it.ItemTypeName, '') AS ItemTypeName,
                ISNULL(o.OsName, '') AS OsName
            FROM TbItems AS i
            INNER JOIN TbCategories AS c
                ON i.CategoryId = c.Id
            LEFT JOIN TbItemTypes AS it
                ON i.ItemTypeId = it.Id
            LEFT JOIN TbOs AS o
                ON i.OsId = o.Id;
            """);

            // 2. VwItemCategories
            migrationBuilder.Sql("""
            CREATE VIEW VwItemCategories AS
            SELECT
                i.ItemName,
                i.SalesPrice,
                c.CategoryName,
                i.PurchasePrice,
                i.ImageName,
                i.Id AS ItemId,
                c.Id AS CategoryId
            FROM TbItems AS i
            INNER JOIN TbCategories AS c
                ON i.CategoryId = c.Id;
            """);

            // 3. VwItemsOutOfInvoices
            migrationBuilder.Sql("""
            CREATE VIEW VwItemsOutOfInvoices AS
            SELECT
                i.ItemName,
                c.CategoryName,
                CAST(pi.InvoicePrice AS decimal(8,2)) AS InvoicePrice,
                CAST(i.PurchasePrice AS decimal(8,2)) AS PurchasePrice
            FROM TbPurchaseInvoiceItems AS pi
            INNER JOIN TbItems AS i
                ON pi.ItemId = i.Id
            INNER JOIN TbCategories AS c
                ON i.CategoryId = c.Id;
            """);

            // 4. VwSalesInvoices
            migrationBuilder.Sql("""
    CREATE VIEW VwSalesInvoices AS
    SELECT
        si.Id AS InvoiceId,
        si.UserId,
        u.UserName AS Name,
        u.Email,
        si.OrderStatus,
        si.Phone,
        si.Address,
        si.City,
        si.TrackingNumber,
        si.SessionId,
        si.PaymentIntentId,
        si.PaymentStatus,
        si.PaymentDate,
        si.InvoiceDate,
        si.DelivryDate,
        si.DelivryManId,
        si.Notes,
        si.Total
    FROM TbSalesInvoices AS si
    INNER JOIN AspNetUsers AS u
        ON si.UserId = u.Id;
    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop views in reverse creation order

            migrationBuilder.Sql("""
            DROP VIEW IF EXISTS VwSalesInvoices;
            """);

            migrationBuilder.Sql("""
            DROP VIEW IF EXISTS VwItemsOutOfInvoices;
            """);

            migrationBuilder.Sql("""
            DROP VIEW IF EXISTS VwItemCategories;
            """);

            migrationBuilder.Sql("""
            DROP VIEW IF EXISTS VwItems;
            """);
        }

       
      
    }
}
