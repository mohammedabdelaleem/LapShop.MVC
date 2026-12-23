# LapShop database audit

- **Date:** 23 December 2026
- **Database:** `LapShop` on the local default instance (SQL Server 2025 Developer), confirmed with `DB_NAME()` before any write
- **Scope:** all 25 user tables, the 4 views, and the code that reads them
- **State described:** before the content population. For the result, see [LapShop_Database_Population_Report.md](LapShop_Database_Population_Report.md).

## Summary

- The catalog, accounts and demo orders were complete and consistent.
- Four content tables were empty and left visible gaps: `TbSettings`, `TbSlider`, `TbPages` and `TbReviews`.
- The other 11 empty tables should stay empty.
- **`TbReviews` is not a product review table.** It stores contact-form messages and has no product, rating, date, status or user column.

## Project structure

The solution is one ASP.NET Core MVC project (.NET 9).

| Part | Role |
|---|---|
| `Controllers/`, `Views/`, `ViewComponents/` | Public website |
| `Areas/Admin/` | Admin Dashboard, restricted to the Admin role |
| `ApiControllers/` | `/api/Items` and `/api/Setting` |
| `Services/` | Data access and business logic. There is no separate repository layer |
| `Persistance/AppDBContext.cs` | EF Core context. Every cascading delete is converted to Restrict |
| `Persistance/EntitiesConfigurations/` | Seeds the 2 roles, 11 accounts and 11 role links through migrations |
| `scripts/seed/LapShop_DemoSeed.sql` | Catalog seed |

**Images:** the database stores a file name only. Views add `~/Uploads/<Folder>/`. `FileService` gives admin uploads a GUID name.

## Table inventory

Classes: **1** Complete, **2** Needs initial data, **3** Needs demo content, **4** Needs investigation, **5** Should remain empty.

| Table | Type | Rows | Purpose | Depends on | Public site | Admin | Class |
|---|---|---:|---|---|---|---|---|
| `TbItems` | Content | 33 | Products (32 active, 1 soft-deleted) | Categories, ItemTypes, Os | Yes | Yes | 1 |
| `TbItemImages` | Content | 88 | Product galleries | Items | Yes | Yes | 1 |
| `TbCategories` | Lookup | 5 | Brands | none | Yes | Yes | 1 |
| `TbItemTypes` | Lookup | 6 | Gaming, Ultrabook and so on | none | Yes | Yes | 1 |
| `TbOs` | Lookup | 3 | Operating systems | none | Yes | Yes | 1 |
| `TbSettings` | Configuration | 0 | Single row: name, description, phone, links, logo, banners | none | Yes | Yes | 2 |
| `TbPages` | Content | 0 | Static pages | none | Yes | Yes | 2 |
| `TbSlider` | Content | 0 | Home page slides | none | Yes | Yes | 3 |
| `TbReviews` | Content | 0 | Contact-form messages shown on `/Review` | none | Yes | No page | 3 |
| `TbSalesInvoices` | Transactional | 5 | Orders | AspNetUsers | My orders | Yes | 1 |
| `TbSalesInvoiceItems` | Transactional | 10 | Order lines | SalesInvoices, Items | My orders | Yes | 1 |
| `TbItemDiscount` | Transactional | 0 | Discount per product | Items | No | No | 5 |
| `TbSuppliers` | Lookup | 0 | Suppliers | none | No | No | 5 |
| `TbPurchaseInvoices` | Transactional | 0 | Purchases from suppliers | Suppliers | No | No | 5 |
| `TbPurchaseInvoiceItems` | Transactional | 0 | Purchase lines | PurchaseInvoices, Items | No | No | 5 |
| `TbCashTransacion` | Transactional | 0 | Cash movements | none | No | No | 5 |
| `TbBusinessInfo` | Transactional | 0 | Business details of a customer | AspNetUsers | No | No | 5 |
| `AspNetUsers` | Identity | 11 | 1 admin, 10 members | Items (optional) | Yes | Yes | 1 |
| `AspNetRoles` | Identity | 2 | Admin, Member | none | Yes | Yes | 1 |
| `AspNetUserRoles` | Identity | 11 | Role links | Users, Roles | Yes | Yes | 1 |
| `AspNetUserClaims` | Identity | 0 | Extra user claims | Users | No | No | 5 |
| `AspNetRoleClaims` | Identity | 0 | Extra role claims | Roles | No | No | 5 |
| `AspNetUserLogins` | Identity | 0 | External logins | Users | No | No | 5 |
| `AspNetUserTokens` | Identity | 0 | Security tokens | Users | No | No | 5 |
| `__EFMigrationsHistory` | System | 2 | Applied migrations | none | No | No | 1 |

No table was left in class 4. The one unclear table, `TbReviews`, was resolved by reading its entity, service and views.

**Views** (computed, no data of their own): `VwItems`, `VwItemCategories`, `VwItemsOutOfInvoices`, `VwSalesInvoices`.

**Not in the schema:** a brands table (categories act as brands), product reviews or ratings, FAQ, newsletter, shipping, payment configuration, navigation, notifications, audit logs, and a cart table (the cart is a cookie).

## Tables that needed data

| Table | What was missing |
|---|---|
| `TbSettings` | The footer had no description or phone number. The admin settings page cannot save until a first row exists, because `SettingsService.UpdateAsync` only updates |
| `TbPages` | The header and footer link to page Id 1 (About us) and the footer to Id 3 (Terms of use). Both showed "Page not found" |
| `TbSlider` | The home page had no hero section |
| `TbReviews` | `/Review` showed "No messages yet" |

## Tables that stay empty

| Table | Reason |
|---|---|
| `TbItemDiscount` | No page or service reads it. A row would promise a discount that checkout does not apply |
| `TbSuppliers`, `TbPurchaseInvoices`, `TbPurchaseInvoiceItems` | No page or service uses them. Rows would be invented purchase records |
| `TbCashTransacion` | Would be fake financial transactions |
| `TbBusinessInfo` | Holds personal business details, and nothing reads it |
| `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens` | Written by ASP.NET Core Identity only |

## Catalog review

These checks found no problems:

- Every gallery row points to a product, and every referenced product and category image file exists.
- Every active product has exactly one default gallery image, and it matches the product's main image.
- No product name is repeated, and no active product is missing a specification or description.
- Every sales price is above the purchase price, and every order total matches its lines.

Points to know:

- **Product 33, "ZZ UI Test Laptop", is active and public.** It is left over from earlier admin testing and appears first under Latest arrivals. It was not changed, because this task must not remove or alter existing products.
- Product 32, "QA Test Laptop (temporary)", is already soft-deleted and hidden.
- Item types and operating systems have no image, and no page shows one.
- Category pages show at most 10 products, an existing limit.
