# LapShop database population report

- **Date:** 23 December 2026
- **Database:** `LapShop`, local default instance
- **Script:** [`scripts/seed/LapShop_ContentSeed.sql`](../../scripts/seed/LapShop_ContentSeed.sql)
- **Audit:** [LapShop_Database_Audit.md](LapShop_Database_Audit.md)

## Result

18 rows were added to 4 tables. The other 21 tables are unchanged: their row counts and SHA-256 content hashes match the values taken before the work.

**Not verified:** the signed-in Admin Dashboard pages. See [Verification](#verification).

## Backup

A full copy-only backup was taken before any write and passed `RESTORE VERIFYONLY`:

`C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup\LapShop_PreContent_20261223.bak`

The only earlier backup, `LapShop_PreSeed_20261222.bak`, predates the catalog and orders, so it was not suitable.

## Before and after

| Table | Before | After | Inserted | Existing rows updated | Left empty on purpose | Check |
|---|---:|---:|---:|---:|---|---|
| `TbSettings` | 0 | 1 | 1 | 0 | No | One row, loaded by the site |
| `TbSlider` | 0 | 5 | 5 | 0 | No | No duplicates, all files exist |
| `TbPages` | 0 | 2 | 2 | 0 | No | Both links open |
| `TbReviews` | 0 | 10 | 10 | 0 | No | No duplicates, all accounts exist |
| `TbItems` | 33 | 33 | 0 | 0 | No | Hash unchanged |
| `TbItemImages` | 88 | 88 | 0 | 0 | No | Hash unchanged |
| `TbCategories` | 5 | 5 | 0 | 0 | No | Hash unchanged |
| `TbItemTypes` | 6 | 6 | 0 | 0 | No | Hash unchanged |
| `TbOs` | 3 | 3 | 0 | 0 | No | Hash unchanged |
| `TbSalesInvoices` | 5 | 5 | 0 | 0 | No | Hash unchanged |
| `TbSalesInvoiceItems` | 10 | 10 | 0 | 0 | No | Hash unchanged |
| `TbItemDiscount` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `TbSuppliers` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `TbPurchaseInvoices` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `TbPurchaseInvoiceItems` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `TbCashTransacion` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `TbBusinessInfo` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `AspNetUsers` | 11 | 11 | 0 | 0 | No | Hash unchanged, passwords included |
| `AspNetRoles` | 2 | 2 | 0 | 0 | No | Hash unchanged |
| `AspNetUserRoles` | 11 | 11 | 0 | 0 | No | Hash unchanged |
| `AspNetUserClaims` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `AspNetRoleClaims` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `AspNetUserLogins` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `AspNetUserTokens` | 0 | 0 | 0 | 0 | Yes | Hash unchanged |
| `__EFMigrationsHistory` | 2 | 2 | 0 | 0 | No | Hash unchanged |

The two new `TbPages` rows were corrected once after insertion, to make their section headings smaller. The script contains the same correction.

## What was added

### Site settings (Id 1)

| Field | Value |
|---|---|
| Website name | LapShop |
| Description | LapShop is an online laptop store. Browse gaming, business, creator and everyday laptops, compare their specifications and order online. |
| Contact number | `+201030632293`, already published on the Contact page |
| Logo | `0198abf6-5bcc-78e4-a3c2-da153ebd1cd1.png`, an existing file |
| Middle banner | `0198a1de-927a-7d27-aeb7-d487aec9b3c1.jpg`, an existing file |
| Last banner | Empty. The other existing banner advertises "Extra 20% off", which the store does not offer |
| Social links | Empty. The project has no store accounts, and the footer hides empty links |

The favicon, currency and language are not stored in this table.

### Slides (Ids 6 to 10)

See the [slider implementation report](../ui/LapShop_Slider_Implementation_Report.md).

### Pages

| Id | Title | Content |
|---:|---|---|
| 1 | About us | What the catalog covers and how to use the site |
| 3 | Terms of use | How accounts, prices, orders, payment and messages work in the application |

The ids are fixed because the layout links to them. The Terms page makes no promise about delivery, returns or warranty, because the project defines none. It is not legal text and needs review before real use.

### Customer messages (Ids 1 to 10)

- There is one message for each of the 10 member accounts, signed "Demo Member N" like the existing demo orders.
- They mix positive, neutral and critical opinions, and short and longer texts. Product facts in them were checked against `TbItems`.
- None claims a purchase. The five demo orders are still Pending and unpaid.

## Not possible with the current schema

`TbReviews` has only `Id`, `Name`, `Email`, `Subject` and `Message`. These requested items would need a schema change, so they were not done:

- Star ratings and average ratings
- Reviews on product pages, and review counts
- Review dates, approval status and verified-purchase marks

There is also no admin page for these messages.

## Why SQL was used

- **Settings:** the application cannot create the first row.
- **Slides:** the admin upload renames files to GUIDs, and the requested file names had to be kept.
- **Pages:** they need fixed ids.

The script only inserts, checks for existing rows first, runs in one transaction, and stops on any database other than `LapShop`. Later runs added 0 rows.

## Verification

| Check | Result |
|---|---|
| Build | 0 errors, 97 warnings, the same count as in earlier reports |
| `DBCC CHECKCONSTRAINTS`, disabled or untrusted foreign keys | No violations, none |
| Home page | 5 slides, 4 categories, 3 product sections, banner, logo, footer text and phone all shown |
| Slider | Autoplay, next, previous and dots work in the right order |
| Products 1 to 31 and all 5 category pages | All load, no broken images |
| Laptop list, About us, Terms, Contact, Customer messages | All load, 10 messages shown |
| Phone width (390 px) and dark theme | Home page loads, no horizontal scrolling |
| HTTP or JavaScript errors in the browser | None |
| Admin pages, signed out | `/Admin/Slider/List` redirects to login, as expected |
| **Admin pages, signed in** | **Not tested.** The demo guide says to type the demo passwords yourself, so this session did not read or enter them. The Chrome extension, which would let you sign in and share the tab, was not connected |
| Contact form submission, cart and checkout | Not tested, because they would write new records |

The browser checks used headless Microsoft Edge against `https://localhost:7128`.

## Open issues

1. **Check the admin pages.** Sign in and open Site settings, Home sliders, Pages, Products and Categories.
2. **The admin settings form requires all five social links and a contact number.** The browser will block saving until they are filled, even though the store treats the links as optional.
3. **"ZZ UI Test Laptop" (product 33) is still public.** Remove it from Admin, Products.
4. **`README.md` contains unresolved merge conflict markers** from the merge commit `57cc552`. They were left for you to resolve.
5. **README text is now outdated** where Known limitations and Future improvements say the slider and settings are empty. Only the Screenshots section was in scope.
6. **Missing business information:** social media accounts, and delivery, return and warranty policies.
7. **Stripe keys are empty,** so payment cannot be completed. They were not touched.
