# LapShop — Seeding Analysis (Phases 1 and 2)

Date: 2026-12-22 · Branch: `feature/storefront-redesign`

## 1. Application architecture

- One ASP.NET Core MVC project (`LapShop.MVC`, .NET, EF Core + SQL Server, ASP.NET Identity, Mapster, Stripe.net). There is no test project in `LapShop.sln`.
- Storefront controllers are in `Controllers/` (Home, Item, Order, Auth, Page, Review). The admin area is `Areas/Admin` and every controller there has `[Authorize(Roles = "Admin")]`.
- Data access goes through services in `Services/` that use `AppDBContext` directly. Read pages query the SQL views `VwItems`, `VwItemCategories` and `VwSalesInvoices`.
- The cart is not stored in the database. It is a JSON cookie named `Cart_<userId>`, so each user has their own cart. An order is a `TbSalesInvoices` row plus `TbSalesInvoiceItems` rows.
- Payment: `OrderController.PlaceOrder` saves the order first, then creates a Stripe Checkout session using `StripeKeys:SecretKey`.

## 2. Entities that matter for the catalog

| Entity | Key columns | Notes |
|---|---|---|
| `TbItems` | ItemName, SalesPrice, PurchasePrice, CategoryId*, ItemTypeId*, OsId*, ImageName, Processor, Gpu, RamSize, HardDisk, ScreenSize, ScreenReslution, Weight, Description (≤500), CurrentState | *These are NOT NULL foreign keys. `CurrentState = 0` means soft-deleted. |
| `TbItemImages` | ItemId, ImageName, IsDefault | The gallery on the details page. Exactly one row should have `IsDefault = 1`, and it matches `TbItems.ImageName`. |
| `TbCategories` | CategoryName, ImageName, ShowInHomePage | The category images in `Uploads/Categories` are brand images, so **categories act as brands**. |
| `TbItemTypes` | ItemTypeName | Shown as "Type" on the details page and used as an admin filter. There is no admin UI to manage item types. |
| `TbOs` | OsName | Shown as "Operating system". There is no admin UI to manage OS rows. |

These fields **do not exist** and were not invented: Brand (the category is used instead), stock quantity, and condition (condition appears only in the name and description, e.g. "Certified Refurbished").

`VwItems` uses an INNER JOIN to `TbCategories`, so a product without a category would not appear anywhere.

## 3. Database findings (before seeding)

- Target: SQL Server instance `.` (host `Lemo`), database `LapShop`, taken from `appsettings.json` `ConnectionStrings:constr`. This is the local development database the app uses.
- Migrations applied: `20261129232440_startAgain` and `20261129233336_addViews`. No migration was added or run.
- Row counts: AspNetUsers 11, AspNetRoles 2, AspNetUserRoles 11. **Every catalog table was empty**: TbItems, TbItemImages, TbCategories, TbItemTypes, TbOs, TbSalesInvoices, TbSlider and TbSettings all had 0 rows.
- Accounts: `admin@lap-shop.com` has the Admin role. `member1`–`member10@lap-shop.com` have the Member role. All are email-confirmed, not disabled and not locked out. The brief mentions 5 members; members 6–10 also exist and were left untouched.
- Login check before any change: all six requested accounts logged in. The admin could open `/Admin/Item/List`; members were redirected to `/Auth/AccessDenied`.
- Safety steps before writing anything:
  - A copy-only backup: `C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup\LapShop_PreSeed_20261222.bak`.
  - A SHA-256 fingerprint of users, password hashes, security stamps and role links, which was compared again after testing.

## 4. Image conventions

- Upload: `FileService.UploadImageAsync` saves to `wwwroot/Uploads/<Folder>/<Guid v7><ext>` and returns **the file name only**.
- Display: views build `~/Uploads/Items/<ImageName>` and `~/Uploads/Categories/<ImageName>`. `x.png` is the fallback when no file is uploaded.
- All 8 folders under `C:\Users\moham\Downloads\Uploads\LAPSHOP` already exist in `wwwroot/Uploads` with the same file names (153 of 153 Items files are present; `wwwroot` has 7 extra webp files). **Nothing had to be copied, renamed or moved.**

## 5. Seeding strategy

- An additive T-SQL script, `scripts/seed/LapShop_DemoSeed.sql`, run with `sqlcmd`. It needs no app code change, no migration and no `HasData`, so app startup behaviour is unchanged.
- Natural keys: `CategoryName`, `ItemTypeName`, `OsName`, `ItemName`. Each insert is guarded by `NOT EXISTS`, whatever the row's `CurrentState`.
- Gallery rows are added only to products that have no image rows yet.
- Everything runs in one transaction with `XACT_ABORT`. The script refuses any database other than `LapShop`, needs the admin account (used as `CreatedBy`), and uses no UPDATE, DELETE, TRUNCATE or DDL.
- Lookup rows (5 brand categories, 6 item types, 3 OS rows) had to be created because the FK columns on `TbItems` are NOT NULL and all three tables were empty. `ShowInHomePage = 1` is set on categories because the admin item form's category drop-down only lists such categories.

## 6. Risks and constraints

- **Checkout:** the Stripe keys in `appsettings.json` are empty, so `PlaceOrder` cannot finish (see the verification report).
- **Admin edit bugs** (existing, not changed): saving an item clears `Description`, because the form has no Description field. Each save also adds a duplicate gallery row, and replacing an image deletes the old file while its gallery rows remain. Admin tests were therefore run on a temporary product only.
- **Images:** almost all laptop photos are Dell or Alienware. The only other brands with photos are one HP, two ASUS ROG and one Huawei. There are no photos for Apple, Lenovo, Acer or MSI, so those brands were not seeded rather than being given misleading photos.
