# LapShop: README and Technical Documentation Report

Date: 2026-12-23. This was a documentation-only task. No application code, database records, schema, migrations, users, roles or image files were changed, and nothing was staged, committed or pushed.

## 1. Files created

| File | Purpose |
|---|---|
| `docs/architecture/SYSTEM_ARCHITECTURE.md` | Project structure, layers, startup and middleware, request lifecycle, design decisions |
| `docs/architecture/DATABASE_DESIGN.md` | Entities, ER diagram, foreign keys and delete rules, views, galleries, order ownership, constraints |
| `docs/architecture/SHOPPING_AND_ORDER_FLOW.md` | Cart lifecycle, checkout, order creation versus payment, Stripe limitation, admin order states |
| `docs/architecture/SECURITY_REVIEW.md` | Authentication, authorization, ownership checks, secrets, 12 findings with remediation |
| `docs/screenshots/storefront-home.png` | Copy of `docs/testing/screenshots/shot_home.png` |
| `docs/screenshots/catalog-all-laptops.png` | Copy of `docs/testing/screenshots/shot_list.png` |
| `docs/screenshots/product-details-gallery.png` | Copy of `docs/testing/screenshots/shot_details.png` |
| `docs/testing/LapShop_README_Documentation_Report.md` | This report |

## 2. Files updated

| File | Change |
|---|---|
| `README.md` | Replaced the one-line placeholder (`# LapShop`) with the full project README |

No other existing file was modified. The five earlier testing reports, the CSV, the seed script and the original screenshots are unchanged.

## 3. Screenshots selected

All three existing screenshots were judged suitable and copied, with descriptive names. The originals stay in `docs/testing/screenshots/`, and the SHA-256 hashes of the copies match the originals.

| Original | README copy | Why it is suitable |
|---|---|---|
| `shot_home.png` | `storefront-home.png` | Real render of the home page with seeded data; signed out, so no personal data |
| `shot_list.png` | `catalog-all-laptops.png` | Shows the "31 products" catalog page |
| `shot_details.png` | `product-details-gallery.png` | Shows the gallery thumbnails, description, specifications and related items |

Notes:

- These are tall full-page captures (1400 px wide).
- **Image rights:** the product photos come from the project's own upload folders, and their origin and licence were not checked. Whether to publish them in a public repository is the owner's decision.

Screenshots that would still help, and do not exist: the cart, checkout, **My orders**, the admin product list, and the admin image gallery. The README lists these without pretending they exist.

## 4. Verification performed

### Source code (read, not modified)

- **Project and startup:** `LapShop.sln` (one project), `LapShop.MVC.csproj` (package versions), `Program.cs`, `DependencyInjection.cs`, `GlobalUsings.cs`, `Properties/launchSettings.json`.
- **Controllers:** all storefront, admin-area and API controllers.
- **Services:** `ItemService`, `ItemImagesService`, `CartService`, `SalesInvoiceService`, `CategoryService`, `FileService`, `EmailService`.
- **Models and persistence:** the core entities, `ShoppingCart` and `ShoppingCartItem`, `AppDBContext`, the three `EntitiesConfigurations`, `Abstractions/Consts/*`.
- **Migrations:** `20261129232440_startAgain` (tables, FKs, indexes, seed data) and `20261129233336_addViews` (view SQL).
- **Views and front end:** key views (Register role picker, Checkout form, the admin Item Edit form, which has no Description field, and `Html.Raw` usages), both layouts, and `wwwroot/lib` versions (Bootstrap 5.3.3, jQuery 3.7.1).
- **Configuration:** inspected with secret values redacted. Stripe keys and the SMTP user and password are empty; `dotnet user-secrets list` reports no secrets.

### Architecture claims confirmed in code

- It is a single MVC project with Controllers → Services (interfaces, scoped) → `AppDBContext` → SQL Server. There is no repository layer and no Clean or Onion layering.
- `AppDBContext : IdentityDbContext<ApplicationUser>`. As a result, `ApplicationRole` is stored with a `Discriminator` column in `AspNetRoles` (confirmed in the migration).
- Every cascading foreign key is converted to `Restrict`. The migration creates order and item foreign keys with no ON DELETE action.
- The cart is a cookie `Cart_<userId>`; there is no cart table.
- Order lines take `InvoicePrice` from the cart cookie.
- The order is saved before the Stripe call. The success and cancel URLs are hardcoded to `https://localhost:7128/`. There is no webhook.
- The home page shows 4 categories (`GetAllInShortAsync(4)`), so Huawei, fifth alphabetically, has no home tile.
- FluentValidation validators exist but are not registered, and the JwtBearer package is referenced but not configured.
- Session is registered, but nothing in the code uses it.

### Demo-data counts (re-checked with read-only `SELECT` queries on `LapShop`)

| Item | Expected | Database |
|---|---:|---:|
| Active categories | 5 | 5 |
| Item types | 6 | 6 |
| Operating systems | 3 | 3 |
| Active products | 31 | 31 (32 rows including the soft-deleted QA product) |
| Gallery images | 85 | 85 |
| Distinct category images | 5 | 5 (85 + 5 = 90 images) |
| Price range | $279–$3,199 | 279.00–3199.00 |
| Dell / Alienware / ASUS ROG / HP / Huawei | 17 / 10 / 2 / 1 / 1 | 17 / 10 / 2 / 1 / 1 |
| Orders | 5 Pending/Pending, SessionId NULL | 5, matching totals |
| Role links | Admin 1, Member 10 | Admin 1, Member 10 |
| Slider / settings rows | 0 / 0 | 0 / 0 |

These match the seed script and the earlier reports.

### Documentation checks

- **Relative links:** 55 links and image references across the README and the four architecture docs were checked with a script, including heading anchors. All resolve; the only link that failed at check time was to this report, which this step creates.
- **Screenshot paths:** all three resolve from `README.md`.
- **Mermaid:**
  - 12 diagrams: README 5, system architecture 2, database 1, shopping flow 4. Code fences are balanced.
  - The diagrams were reviewed by hand for GitHub-compatible syntax, and risky constructs were removed: HTML entities, quotes and `>` in labels, and dotted-link label forms.
  - No Mermaid renderer was available locally (Mermaid CLI is not installed, and installing it was out of scope), so they have **not** been rendered.
- **Secrets:** the new docs were scanned for Stripe key patterns, Identity hash prefixes, `password=` values, user-profile paths and the demo env file name. Nothing was found. The only personal-looking string is the public repository URL in the clone command, taken from `git remote`.

## 5. Claims that could not be verified

| Claim | Why it could not be verified |
|---|---|
| Stripe payment flow (session creation, success page, `Approved` status, refunds) | Keys are empty; it is documented from the code only |
| Registration, password reset email, admin user role toggle and lock, category CRUD, admin order processing, shipping and cancel, pages, sliders, settings, `api/*` | Not exercised; labelled "implemented, not tested" |
| All security findings S1–S10 and S12 | Found by code inspection; not exploited. S11 (null-password 500) was seen at runtime earlier. |
| Whether the GitHub repository is public | Not checked; this affects the severity of S5 |
| Mermaid rendering on GitHub | Syntax reviewed by hand; not rendered |
| `dotnet ef database update` on a fresh database with the current migration set | Not run; the task forbids running migrations |

## 6. Inconsistencies discovered

1. **The seed script is not committed.** The task said the seed script "has already been committed or is being handled separately", but `git status` shows `scripts/` (and all of `docs/`) as **untracked**.
2. **Migration history is mid-change.** The working tree deletes 54 old migration files and adds the uncommitted `startAgain` and `addViews` migrations, while `HEAD` still has the old history. `DATABASE_DESIGN.md` describes the working-tree migrations and says so.
3. **The earlier testing docs contain local machine paths.** The README links to these docs. Paths to the demo env file, the Downloads image source and the SQL backup folder appear in:
   - `LapShop_Demo_Guide.md` (line 8)
   - `LapShop_Feature_Verification_Report.md` (line 5)
   - `LapShop_Image_Mapping_Report.md` (line 7)
   - `LapShop_Seeding_Analysis.md` (lines 35 and 42)

   They contain no secrets, but they reveal the local Windows user folder. They were left unchanged because this task did not cover them; consider redacting them before publishing.
4. **A credential is in git history.** Commit `505d16b`, which is on `origin/master`, contains a non-empty SMTP password in `appsettings.json`. It is documented in the security review as S5, without the value. **The credential should be rotated.**
5. **Wording in the verification report.** It says "Clicking Place Order again", but the button in the UI is labelled **Continue to payment**. The demo guide uses the correct label.
6. **Validation range exceeds the column.** `TbItem.SalesPrice` validation allows up to 9,999,999, but the column is `decimal(8,2)` (max 999,999.99).
7. **Hardcoded audit field.** `CreatedBy` is hardcoded to `"1"` in `ItemService` and `CategoryService`, while the demo seed used the admin's id.
8. **Fixed home-page tile count.** Only the first 4 categories appear on the home page. The demo guide and README list the four that appear (Alienware, ASUS ROG, Dell, HP).

## 7. Final Git status (after this task, nothing staged)

```text
 M LapShop.MVC/LapShop.MVC.csproj                      (pre-existing, not touched)
 D LapShop.MVC/Migrations/<54 old migration files>     (pre-existing, not touched)
 M LapShop.MVC/Persistance/AppDBContext.cs             (pre-existing, not touched)
 M LapShop.MVC/appsettings.json                        (pre-existing, not touched)
 M README.md                                           (this task)
?? LapShop.MVC/Migrations/20261129232440_startAgain.Designer.cs   (pre-existing)
?? LapShop.MVC/Migrations/20261129232440_startAgain.cs            (pre-existing)
?? LapShop.MVC/Migrations/20261129233336_addViews.Designer.cs     (pre-existing)
?? LapShop.MVC/Migrations/20261129233336_addViews.cs              (pre-existing)
?? docs/              (earlier testing docs + this task's architecture docs, screenshots, report)
?? lapshop-storefront-redesign.patch                  (pre-existing)
?? scripts/           (seed script from the earlier task)
```

`git diff --name-only` outside `Migrations/` lists only `LapShop.MVC.csproj`, `AppDBContext.cs` and `appsettings.json`, all pre-existing, plus `README.md`.

## 8. Confirmation

- **Application code:** not modified. No `.cs`, `.cshtml`, `.js`, `.css`, `.json` or `.csproj` file was edited by this task.
- **Database:** not modified. Only read-only `SELECT` queries were run. The seed script was not re-run, and no migrations were created or applied.
- **Users, password hashes and roles:** not touched.
- **Original product images:** not moved, renamed or deleted. Only the three documentation screenshots were copied.
- **Git:** nothing was staged, committed or pushed.
