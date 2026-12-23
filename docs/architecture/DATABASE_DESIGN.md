# LapShop: Database Design

[← Back to README](../../README.md)

Sources: `Persistance/AppDBContext.cs`, `Persistance/EntitiesConfigurations/*`, `Models/*`, and the migrations `20261129232440_startAgain` (schema and seed data) and `20261129233336_addViews` (SQL views). Column types below are as the migrations create them.

> The migration set in the working tree is consolidated into `startAgain` + `addViews`, and the earlier migrations are deleted. At the time of writing, that change is **not yet committed**. The last commit still contains the earlier migration history. See the [documentation report](../testing/LapShop_README_Documentation_Report.md).

## 1. Core entity-relationship diagram

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : "has"
    AspNetRoles ||--o{ AspNetUserRoles : "assigned in"
    TbCategories ||--o{ TbItems : "groups"
    TbItemTypes ||--o{ TbItems : "classifies"
    TbOs ||--o{ TbItems : "runs on"
    TbItems ||--o{ TbItemImages : "gallery"
    AspNetUsers |o--o{ TbSalesInvoices : "places"
    TbSalesInvoices ||--|{ TbSalesInvoiceItems : "contains"
    TbItems ||--o{ TbSalesInvoiceItems : "ordered as"

    AspNetUsers {
        nvarchar450 Id PK
        nvarchar256 Email
        nvarchar100 FirstName
        nvarchar100 LastName
        nvarchar30 City
        nvarchar100 Address
        bit IsDisabled
        int TbItemId FK "nullable, unused"
    }
    AspNetRoles {
        nvarchar450 Id PK
        nvarchar256 Name
        nvarchar21 Discriminator
        bit IsDefault
        bit IsDeleted
    }
    AspNetUserRoles {
        nvarchar450 UserId PK, FK
        nvarchar450 RoleId PK, FK
    }
    TbCategories {
        int Id PK
        nvarchar100 CategoryName
        nvarchar ImageName
        bit ShowInHomePage
        int CurrentState
    }
    TbItemTypes {
        int Id PK
        nvarchar100 ItemTypeName
        int CurrentState
    }
    TbOs {
        int Id PK
        nvarchar100 OsName
        bit ShowInHomePage
        int CurrentState
    }
    TbItems {
        int Id PK
        nvarchar100 ItemName
        decimal SalesPrice "decimal(8,2)"
        decimal PurchasePrice "decimal(8,2)"
        int CategoryId FK
        int ItemTypeId FK
        int OsId FK
        nvarchar200 ImageName "main image"
        nvarchar500 Description
        nvarchar100 Processor
        int RamSize
        nvarchar100 Gpu
        nvarchar100 HardDisk
        nvarchar50 ScreenSize
        nvarchar100 ScreenReslution
        nvarchar50 Weight
        int CurrentState
    }
    TbItemImages {
        int Id PK
        int ItemId FK
        nvarchar200 ImageName
        bit IsDefault
    }
    TbSalesInvoices {
        int Id PK
        nvarchar450 UserId FK
        datetime InvoiceDate
        nvarchar UserName
        nvarchar Phone
        nvarchar City
        nvarchar Address
        nvarchar OrderStatus
        nvarchar PaymentStatus
        decimal Total "decimal(18,2)"
        nvarchar SessionId "Stripe"
        nvarchar PaymentIntentId "Stripe"
        nvarchar TrackingNumber
    }
    TbSalesInvoiceItems {
        int Id PK
        int InvoiceId FK
        int ItemId FK
        int Qty
        decimal InvoicePrice "decimal(8,2)"
        decimal Total "decimal(18,2)"
    }
```

The **shopping cart is not in the database**. It is a cookie; see [section 5](#5-shopping-cart-not-a-table).

## 2. Entities

### Identity

| Table | Entity | Notes |
|---|---|---|
| `AspNetUsers` | `ApplicationUser : IdentityUser` | Adds `FirstName`, `LastName` (100), `City` (30), `Address` (100) and `IsDisabled`. The id is a Guid v7 string generated in the constructor. Also has a nullable `TbItemId` foreign key to `TbItems`. It is created by EF from the `TbItem.Users` navigation and not used by any code. |
| `AspNetRoles` | `ApplicationRole : IdentityRole` | Adds `IsDefault` and `IsDeleted`. `AppDBContext` inherits `IdentityDbContext<ApplicationUser>`, whose role type is the base `IdentityRole`, so EF maps `ApplicationRole` as a table-per-hierarchy subtype with a `Discriminator` column. Both new columns are therefore nullable in the database. |
| `AspNetUserRoles` | `IdentityUserRole<string>` | Join table: users and roles are **many-to-many**. |
| `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims` | Identity defaults | Not used by app code. |

Seed data (`HasData`): roles `Admin` and `Member` (`Member` has `IsDefault = true`), one admin user, ten member users (`member1`–`member10`), and their role links. The seed includes password hashes and security stamps from `Abstractions/Consts/DefaultUsers.cs`; see the [security review](SECURITY_REVIEW.md).

### Catalog

| Table | Entity | Purpose |
|---|---|---|
| `TbCategories` | `TbCategory` | Product category, used as the **brand**. `ImageName` is a file in `wwwroot/Uploads/Categories`. `ShowInHomePage` makes the category eligible for home-page tiles (the home page takes the first 4 alphabetically). |
| `TbItemTypes` | `TbItemType` | Product type (Gaming, Ultrabook, …). |
| `TbOs` | `TbO` | Operating system. EF scaffolding turned "TbOs" into the singular "TbO". |
| `TbItems` | `TbItem` | A product: name, sales and purchase price, specifications, description, main `ImageName`, and the three lookup foreign keys. There is **no stock or quantity column**. |
| `TbItemImages` | `TbItemImage` | One row per gallery image. `IsDefault` marks the main image. |

### Orders

| Table | Entity | Purpose |
|---|---|---|
| `TbSalesInvoices` | `TbSalesInvoice` | One order. It stores the owner (`UserId`), a snapshot of the delivery details typed at checkout (`UserName`, `Phone`, `City`, `Address`, `Notes`), `OrderStatus`, `PaymentStatus`, `Total`, the Stripe ids (`SessionId`, `PaymentIntentId`), and shipping fields (`TrackingNumber`, `DelivryManId`, `ShippingDate`, `DelivryDate`). |
| `TbSalesInvoiceItems` | `TbSalesInvoiceItem` | One order line: `ItemId`, `Qty`, `InvoicePrice` (unit price at order time) and `Total`. |

Status values are plain strings from `SharedData.Status`: `Pending`, `Approved`, `Proccessing` (spelled this way in the code), `Shipped`, `Cancelled`, `Refund`, `Rejected`. The database has no constraint on these values.

### Content and other tables

| Table | Used by |
|---|---|
| `TbSlider` | Admin `SliderController`, home-page slider (currently 0 rows) |
| `TbSettings` | Admin `SettingsController`, `api/Setting`, layout branding (currently 0 rows) |
| `TbPages` | Admin `PageController`, storefront `PageController.Index` |
| `TbReviews` | Contact form (`PageController.SendReview`), `ReviewController` |
| `TbSuppliers`, `TbPurchaseInvoices`, `TbPurchaseInvoiceItems`, `TbItemDiscount`, `TbCashTransacion`, `TbBusinessInfo` | In the model and schema; no controller manages them in the current code |

### SQL views (keyless entities)

| View | Definition (from `addViews`) | Used by |
|---|---|---|
| `VwItems` | `TbItems` **INNER JOIN** `TbCategories`, LEFT JOIN `TbItemTypes` and `TbOs`, adding `CategoryName`, `ItemTypeName` and `OsName` | Product lists, details, related items, `api/Items` |
| `VwItemCategories` | `TbItems` INNER JOIN `TbCategories` | Not used by the controllers reviewed |
| `VwItemsOutOfInvoices` | `TbPurchaseInvoiceItems` joined to items and categories | Not used by the controllers reviewed |
| `VwSalesInvoices` | `TbSalesInvoices` **INNER JOIN** `AspNetUsers`, adding the user's `UserName` and `Email` | **My orders** (filtered by `UserId`), admin order list |

## 3. Relationships and foreign keys

| Relationship | Type | FK column | Database delete rule |
|---|---|---|---|
| Category → Items | 1 : many | `TbItems.CategoryId` (required) | NO ACTION |
| Item type → Items | 1 : many | `TbItems.ItemTypeId` (required) | NO ACTION |
| OS → Items | 1 : many | `TbItems.OsId` (required) | NO ACTION |
| Item → Gallery images | 1 : many | `TbItemImages.ItemId` (required) | NO ACTION |
| User → Orders | 1 : many | `TbSalesInvoices.UserId` (nullable in the database) | NO ACTION |
| Order → Order lines | 1 : many | `TbSalesInvoiceItems.InvoiceId` (required) | NO ACTION |
| Item → Order lines | 1 : many | `TbSalesInvoiceItems.ItemId` (required) | NO ACTION |
| Users ↔ Roles | many : many | `AspNetUserRoles (UserId, RoleId)` | NO ACTION / Restrict |

`AppDBContext.OnModelCreating` loops over every foreign key and changes `Cascade` to `Restrict`. The relationships above that are explicitly configured use `ClientSetNull` or the default. As a result, **no foreign key cascades deletes in the database**. `TbSalesInvoice` → `TbSalesInvoiceItems` is configured twice: once with `Cascade` and then again with `ClientSetNull`. The later configuration wins, and the migration creates the foreign key with no ON DELETE action.

## 4. How product galleries work

1. Each image file is saved as `wwwroot/Uploads/Items/<Guid v7>.<ext>`, and a `TbItemImages` row stores the file name.
2. Exactly one row per product should have `IsDefault = 1`. `ItemImagesService.SetDefaultAsync` sets it on the chosen row, clears it on the rest, and copies that file name into `TbItems.ImageName`.
3. List pages use `TbItems.ImageName` (through `VwItems`). The details page loads every `TbItemImages` row for the product, default first.
4. Deleting the default image promotes another image to default, or sets `TbItems.ImageName = 'x.png'` if none are left.
5. Deleting a product (soft delete) removes all of its `TbItemImages` rows and their files.

In the demo data, 31 products have 85 gallery rows, and each product has exactly one default that matches `TbItems.ImageName` (verified by SQL).

## 5. Shopping cart (not a table)

`CartService` keeps a `ShoppingCart` object (`UserId`, `Items`, `Total`) serialised as JSON with Newtonsoft.Json. It is stored in a cookie named `Cart_<userId>` (HttpOnly, Secure, expires after 10 days). Each `ShoppingCartItem` holds `ItemId`, `ItemName`, `IamgeName` (spelled this way in the code), `Quantity`, `Price` and `Total`. The cart becomes database rows only at checkout, when it is copied into `TbSalesInvoices` and `TbSalesInvoiceItems`.

## 6. How orders are tied to their owners

- `CartService.SaveOrderAsync` sets `TbSalesInvoice.UserId` and `CreatedBy` from the signed-in user's `ClaimTypes.NameIdentifier`. The checkout form does not supply them.
- **My orders** (`SalesInvoiceService.GetAllByUserIdAsync`) filters `VwSalesInvoices` by that `UserId`.
- `OrderController.Details` returns 404 unless `order.UserId == currentUserId` or the user is an admin.
- `OrderController.OrderSuccess` does **not** check ownership; see the [security review](SECURITY_REVIEW.md).

## 7. Important constraints and gaps

| Item | Status |
|---|---|
| Primary keys | Identity `int` keys for `Tb*` tables; `nvarchar(450)` string keys for Identity tables |
| Unique indexes | Only the Identity defaults (`UserNameIndex`, `RoleNameIndex`). There is **no** unique constraint on `TbItems.ItemName` or `TbCategories.CategoryName`. The demo seed script prevents duplicates with `NOT EXISTS` checks instead. |
| Indexes on foreign keys | Present for `CategoryId`, `ItemTypeId`, `OsId`, `TbItemImages.ItemId`, `TbSalesInvoices.UserId`, `TbSalesInvoiceItems.InvoiceId` and `ItemId` |
| Soft delete | `CurrentState` (1 active, 0 deleted) on products, categories, item types, OS and invoices. Queries filter in code; there are no global query filters. Soft-deleting a category does **not** hide its products, because `VwItems` filters only on `TbItems.CurrentState`. |
| Prices | `decimal(8,2)`: up to 999,999.99. Validation allows `SalesPrice` from 50 to 9,999,999, which exceeds the column. |
| Status values | Free text with no check constraint |
| Stock | Not modelled |
| Audit columns | `CreatedBy` and `UpdatedBy` exist, but `ItemService` and `CategoryService` write the constant `"1"` rather than the user's id |
