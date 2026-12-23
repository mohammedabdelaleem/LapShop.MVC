<<<<<<< HEAD
# LapShop

LapShop is a laptop e-commerce web application built with **ASP.NET Core MVC (.NET 9)**, **Entity Framework Core** and **SQL Server**. Customers browse a laptop catalog, keep a cart, check out and track their orders. Administrators manage the catalog, product images and orders from a separate admin area.

The application is a single ASP.NET Core MVC project. It uses ASP.NET Core Identity for accounts and roles, and Stripe Checkout for payments. Stripe is currently **not configured**; see [Payment](#payment) and [Known limitations](#known-limitations).

> **Project status:** working demo with known issues. The catalog is seeded with 31 laptops, and the main admin and customer flows were checked by hand. Payment is not configured, there are no automated tests, and the code has several open security findings. Read [Known limitations](#known-limitations) and the [security review](docs/architecture/SECURITY_REVIEW.md) before running it anywhere public.

---

## Contents

- [Project overview](#project-overview)
- [Key features](#key-features)
- [Technology stack](#technology-stack)
- [System architecture](#system-architecture)
- [Database design](#database-design)
- [Important workflows](#important-workflows)
- [Demo environment](#demo-environment)
- [Screenshots](#screenshots)
- [Setup and installation](#setup-and-installation)
- [Testing and verification](#testing-and-verification)
- [Known limitations](#known-limitations)
- [Future improvements](#future-improvements)
- [Further documentation](#further-documentation)

---

## Project overview

LapShop has two user roles, both stored as ASP.NET Core Identity roles:

| Role | What the role can do |
|---|---|
| **Member** | Browse the catalog, manage a personal cart, check out, and see their own orders (**My orders**). |
| **Admin** | Everything a member can do, plus the `/Admin` area: products, product images, categories, orders, users and roles, content pages, sliders and site settings. |

Anonymous visitors can browse the home page, the product list, product details and category pages. Cart, checkout and order pages require sign-in.

Main business workflows:

1. **Catalog management (Admin):** create and edit products, upload images, choose each product's default image, and manage categories.
2. **Shopping (Member):** browse, add to cart, change quantities, remove items, then check out.
3. **Ordering:** checkout saves an order (a sales invoice plus its line items) for the signed-in user, then hands payment to Stripe Checkout.
4. **Order handling (Admin):** list all orders, mark them as processing or shipped, update delivery details, or cancel them (with a Stripe refund if the order was paid).

---

## Key features

Only features found in the source code are listed. "Verified" means a check was actually run, as recorded in [`docs/testing/LapShop_Feature_Verification_Report.md`](docs/testing/LapShop_Feature_Verification_Report.md). "Implemented" means the code exists but was not exercised.

### Authentication and authorization

| Feature | Status | Where |
|---|---|---|
| Sign in and sign out with ASP.NET Core Identity (cookie authentication, lockout on failed attempts) | Verified (admin and members 1–5) | `Controllers/AuthController.cs`, `DependencyInjection.cs` |
| Registration (new users get the **Member** role unless an admin picks another role) | Implemented, not tested | `AuthController.Register` |
| Password reset by email (token link sent over SMTP) | Implemented, not tested; SMTP is not configured | `AuthController.VerifyEmail`, `ChangePassword`, `Services/EmailService.cs` |
| Roles `Admin` and `Member`, seeded through EF Core `HasData` | Verified | `Persistance/EntitiesConfigurations/*` |
| Admin area restricted with `[Authorize(Roles = "Admin")]` on every admin controller | Verified (members are redirected to `/Auth/AccessDenied`) | `Areas/Admin/Controllers/*` |
| Cart, checkout and order pages restricted with `[Authorize]` | Verified | `Controllers/OrderController.cs` |
| Admin user management: list users, toggle a role, lock or unlock an account | Implemented, not tested | `Areas/Admin/Controllers/UserController.cs` |

### Product catalog

| Feature | Status |
|---|---|
| Product list (all active products, newest first, up to 300) | Verified: 31 products |
| Product details page: price, description, specifications (CPU, RAM, storage, screen size and resolution, OS, type, category) and related products | Verified: all 31 pages |
| Categories, shown as brand tiles on the home page (the first 4 alphabetically with `ShowInHomePage = 1`) and as category pages | Verified: 5 category pages |
| Item types (for example Gaming, Ultrabook) and operating systems as lookup tables | Verified |
| Product image gallery with one default image per product | Verified |
| Soft delete: products and categories have `CurrentState` (1 = active, 0 = deleted) | Verified for products |
| Read-only JSON endpoints `GET /api/Items`, `/api/Items/{id}`, `/api/Items/category/{id}`, `/api/Setting` | Implemented, not tested |

There is **no Brand entity**: categories double as brands. There is **no stock or inventory field**, so stock is not tracked.

### Shopping experience

| Feature | Status |
|---|---|
| Add to cart from product cards and product pages | Verified |
| Change quantities in the cart (AJAX; a quantity of 0 removes the line) | Verified |
| Remove cart items | Verified |
| A separate cart per user, stored in an HttpOnly cookie named `Cart_<userId>` | Verified, including two members in the same browser |
| Checkout form prefilled from the user's profile (name, phone, city, address) | Verified |

### Orders

| Feature | Status |
|---|---|
| Order creation: a `TbSalesInvoices` row plus one `TbSalesInvoiceItems` row per cart line, written in a database transaction | Verified (5 orders) |
| Order and payment status strings: `Pending`, `Approved`, `Proccessing`, `Shipped`, `Cancelled`, `Refund`, `Rejected` | New orders verified as `Pending / Pending` |
| **My orders** shows only the signed-in user's orders | Verified |
| Order details are visible only to the order's owner or an admin; anyone else gets 404 | Verified for every member pair |
| Order totals and line items (quantity × unit price) | Verified for all 5 orders |

### Admin dashboard

| Feature | Status |
|---|---|
| Product list with category and item-type filters | Verified |
| Product create, edit and soft delete | Verified on a temporary product. Edit has known bugs, see [Known limitations](#known-limitations). |
| Image upload on create and edit, extra gallery uploads, set default image, delete image | Verified |
| Category list | Verified |
| Category create, edit and delete | **Implemented, not tested** |
| Order list and details | Verified |
| Order processing, shipping, cancellation and refund | Implemented, not tested |
| Content pages, home-page sliders, site settings | Implemented, not tested; the slider and settings tables are empty |

### Payment

`OrderController.PlaceOrder` saves the order first, then creates a **Stripe Checkout Session** with one line item per cart line, in USD. It then redirects the browser to Stripe's hosted payment page. The success URL (`/Order/OrderSuccess?id=…`) reads the session back from Stripe. If Stripe reports it as `paid`, the order and payment status become `Approved`. Cancelling an order that was paid issues a Stripe refund.

**Payment is not configured.** `StripeKeys:SecretKey` and `StripeKeys:PublishableKey` are empty in `appsettings.json`. Placing an order therefore saves it as `Pending`, and then the Stripe call fails and an error page is shown. No real or test payment has been completed. See [Configure Stripe test keys](#configure-stripe-test-keys-optional).

---

## Technology stack

Versions are taken from `LapShop.MVC/LapShop.MVC.csproj` and the files under `wwwroot/lib`.

| Layer | Technology |
|---|---|
| Language and runtime | C#, .NET 9 (`net9.0`), nullable reference types disabled |
| Web framework | ASP.NET Core MVC with Razor views, areas, view components, and Razor runtime compilation (9.0.8) |
| Data access | Entity Framework Core 9.0.7 with the SQL Server provider, code-first migrations, and four SQL views |
| Database | Microsoft SQL Server |
| Identity | ASP.NET Core Identity 9.0.7 (`IdentityDbContext`, cookie authentication) |
| Mapping | Mapster 7.4.0 (`Adapt`, `ProjectToType`) |
| Payment | Stripe.net 48.5.0 (Checkout Sessions and Refunds) |
| Email | `System.Net.Mail.SmtpClient` (password-reset emails) |
| Storefront UI | Bootstrap 5.3.3, Bootstrap Icons, jQuery 3.7.1, jQuery Validation, and custom CSS and JS (`wwwroot/css/shop.css`, `wwwroot/js/shop/*`) |
| Admin UI | Custom admin panel on Bootstrap 5.3 and Bootstrap Icons, sharing the storefront's light/dark theme tokens (`wwwroot/css/lapshop-base.css`, `wwwroot/css/admin.css`); CKEditor 4 for page content |

Two more packages are referenced but not wired up:

- **FluentValidation 12.0.0.** Validator classes exist under `Contracts/Auth`, but none are registered in DI, so they never run.
- **`Microsoft.AspNetCore.Authentication.JwtBearer`.** It is not configured anywhere.

---

## System architecture

LapShop is one ASP.NET Core MVC project, **`LapShop.MVC`**, in `LapShop.sln`. It is a straightforward layered MVC application: controllers call service classes through interfaces, and the services use the EF Core `AppDBContext` directly. There is no repository layer and no separate domain or infrastructure project.

```mermaid
flowchart LR
    Browser["Browser"]

    subgraph App["LapShop.MVC (ASP.NET Core MVC, .NET 9)"]
        direction TB
        MW["Middleware pipeline<br/>HTTPS, static files, routing,<br/>authentication, authorization"]
        PubCtl["Storefront controllers<br/>Home, Item, Order, Auth, Page, Review"]
        AdmCtl["Admin area controllers<br/>Item, ItemImages, Category, Order,<br/>User, Page, Slider, Settings"]
        ApiCtl["API controllers<br/>api/Items, api/Setting"]
        Views["Razor views and view components"]
        Svc["Services<br/>ItemService, CartService,<br/>SalesInvoiceService, FileService, ..."]
        Ctx["AppDBContext<br/>EF Core + Identity stores"]
        Files["wwwroot/Uploads<br/>Items, Categories, ..."]
    end

    DB[("SQL Server<br/>LapShop database")]
    Stripe["Stripe Checkout API"]
    Smtp["SMTP server"]

    Browser --> MW
    MW --> PubCtl
    MW --> AdmCtl
    MW --> ApiCtl
    PubCtl --> Svc
    AdmCtl --> Svc
    ApiCtl --> Svc
    PubCtl --> Views
    AdmCtl --> Views
    Svc --> Ctx
    Ctx --> DB
    Svc --> Files
    PubCtl --> Stripe
    AdmCtl --> Stripe
    Svc --> Smtp
    Browser -.->|"cart cookie Cart_userId"| PubCtl
```

### Folder responsibilities

| Folder | Responsibility |
|---|---|
| `Program.cs`, `DependencyInjection.cs` | Startup: the middleware pipeline, Identity, cookie options, the DbContext, Mapster, Stripe key, email options, and scoped service registrations |
| `Controllers/` | Storefront MVC controllers: `HomeController`, `ItemController`, `OrderController` (cart, checkout, orders), `AuthController`, `PageController`, `ReviewController` |
| `Areas/Admin/Controllers/` | Admin MVC controllers, all with `[Authorize(Roles = "Admin")]` |
| `ApiControllers/` | `[ApiController]` endpoints under `/api` |
| `Services/` | Business and data-access logic behind interfaces (`IItemService`, `ICartService`, …), registered as scoped |
| `Persistance/` | `AppDBContext` (inherits `IdentityDbContext<ApplicationUser>`) and `IEntityTypeConfiguration` classes that seed roles, users and user-role links |
| `Models/` | EF Core entities (`TbItem`, `TbSalesInvoice`, …), keyless view entities (`VwItem`, `VwSalesInvoice`, …), Identity types, and the cart models |
| `Contracts/` | Response records used for projections (`ItemResponse`, `CategoryResponse`, …) and auth request models |
| `ViewModels/` | View models (`VmHomePage`, `VmItemDetails`, `OrderVm`, …) |
| `ViewComponents/` | `CartSummary`, `SiteBrand`, `SiteBanner`, `SiteFooter` |
| `Mapping/` | Mapster configuration |
| `Abstractions/Consts/` | Role and user constants, status strings, the `StripeKeys` options class |
| `Migrations/` | EF Core migrations, including raw SQL for the four views |
| `Resources/` | `.resx` string resources used by views |
| `wwwroot/` | Static assets; uploaded images live in `wwwroot/Uploads/<Folder>/` |
| `Design/LapShop.drawio` | A design diagram |

### Request lifecycle

1. The request enters the pipeline configured in `Program.cs`, in this order: exception handler and HSTS (outside Development only), `UseHttpsRedirection`, `UseStaticFiles`, `UseRouting`, `UseAuthentication`, `UseAuthorization`, `UseSession`.
2. Routing matches either the area route `{area:exists}/{controller=Home}/{action=Index}/{id?}` or the default route `{controller=Home}/{action=Index}/{id?}`.
3. The Identity cookie, named `Cookie` (HttpOnly, 800-minute sliding expiry), is turned into a `ClaimsPrincipal`. `[Authorize]` and `[Authorize(Roles = "Admin")]` either allow the request or redirect to `/Auth/Login` or `/Auth/AccessDenied`.
4. The controller calls one or more services. Services query `AppDBContext` with LINQ, often through the SQL views (for example `VwItems`), and use Mapster `ProjectToType<T>()` to produce response records.
5. EF Core translates the LINQ into SQL for SQL Server, using the connection string `ConnectionStrings:constr`.
6. The controller renders a Razor view (storefront layout `_ShopLayout`, admin layout `Areas/Admin/Views/Shared/_Layout`), returns JSON (cart AJAX, admin delete), or redirects (to Stripe with a 303 at checkout).

A detailed walkthrough is in [`docs/architecture/SYSTEM_ARCHITECTURE.md`](docs/architecture/SYSTEM_ARCHITECTURE.md).

---

## Database design

The schema is created by EF Core migrations. The tables that matter for the shop are below; the cart is **not** a table.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : "has"
    AspNetRoles ||--o{ AspNetUserRoles : "assigned in"
    TbCategories ||--o{ TbItems : "groups"
    TbItemTypes ||--o{ TbItems : "classifies"
    TbOs ||--o{ TbItems : "runs on"
    TbItems ||--o{ TbItemImages : "gallery"
    AspNetUsers ||--o{ TbSalesInvoices : "places"
    TbSalesInvoices ||--|{ TbSalesInvoiceItems : "contains"
    TbItems ||--o{ TbSalesInvoiceItems : "ordered as"

    AspNetUsers {
        string Id PK
        string Email
        string FirstName
        string LastName
        string City
        string Address
        bool IsDisabled
    }
    AspNetRoles {
        string Id PK
        string Name
        bool IsDefault
        bool IsDeleted
    }
    AspNetUserRoles {
        string UserId PK, FK
        string RoleId PK, FK
    }
    TbCategories {
        int Id PK
        string CategoryName
        string ImageName
        bool ShowInHomePage
        int CurrentState
    }
    TbItemTypes {
        int Id PK
        string ItemTypeName
    }
    TbOs {
        int Id PK
        string OsName
    }
    TbItems {
        int Id PK
        string ItemName
        decimal SalesPrice
        decimal PurchasePrice
        int CategoryId FK
        int ItemTypeId FK
        int OsId FK
        string ImageName
        string Description
        string Processor
        int RamSize
        int CurrentState
    }
    TbItemImages {
        int Id PK
        int ItemId FK
        string ImageName
        bool IsDefault
    }
    TbSalesInvoices {
        int Id PK
        string UserId FK
        string OrderStatus
        string PaymentStatus
        decimal Total
        string SessionId
        string PaymentIntentId
    }
    TbSalesInvoiceItems {
        int Id PK
        int InvoiceId FK
        int ItemId FK
        int Qty
        decimal InvoicePrice
        decimal Total
    }
```

- **One-to-many:** a category, item type or operating system has many products. A product has many gallery images. A user has many orders. An order has many line items, and a product appears in many line items.
- **Many-to-many:** users and roles, through the standard Identity join table `AspNetUserRoles`. There are no other many-to-many relationships.
- **Product galleries:** every image is a `TbItemImages` row that stores only the file name; the file lives in `wwwroot/Uploads/Items/`. One row per product has `IsDefault = 1`, and its file name is copied into `TbItems.ImageName`, which list pages use as the main image.
- **Order ownership:** `TbSalesInvoices.UserId` is a foreign key to `AspNetUsers.Id`, set from the signed-in user's claim when the order is created. **My orders** and order details filter on it.
- **Delete behaviour:** `AppDBContext` converts every cascading foreign key to `Restrict`/`NO ACTION`. Products and categories are soft-deleted through `CurrentState`.
- **Shopping cart:** a JSON cookie (`Cart_<userId>`), not a database table.

Full entity descriptions, constraints, views and secondary tables are in [`docs/architecture/DATABASE_DESIGN.md`](docs/architecture/DATABASE_DESIGN.md).

---

## Important workflows

### 1. User authentication

`AuthController.Login` looks the user up by email and calls `SignInManager.PasswordSignInAsync` with `lockoutOnFailure: true`. On success it sets the Identity cookie and redirects to `returnUrl` or `/`. Identity requires a confirmed email (`SignIn.RequireConfirmedEmail = true`), and the seeded accounts are confirmed. Role checks happen on each request via `[Authorize(Roles = "Admin")]`.

### 2. Product browsing

- `HomeController.Index` loads up to 500 active products from `VwItems`, ordered newest first. It slices them into the home sections (Latest arrivals, Recommended, and so on) and loads 4 home-page categories.
- `ItemController.List` shows up to 300 products.
- `ItemController.GetItemsByCategory` filters by category. It uses the service's default page size of 10, which is a known limitation.

### 3. Product details and image gallery

`ItemController.Details(id)` builds a `VmItemDetails` from three queries:

- the product from `VwItems`, which supplies the category, type and OS names;
- its `TbItemImages` rows, default first;
- up to 10 related products from the same category, priced from $100 below to $500 above this one, in random order.

### 4–5. Cart: add and update quantities

```mermaid
sequenceDiagram
    actor M as Member
    participant OC as OrderController
    participant CS as CartService
    participant IS as ItemService
    participant DB as SQL Server

    M->>OC: GET /Order/AddToCart?itemId=5
    OC->>CS: AddToCart(5, userId)
    CS->>IS: GetAsync(5)
    IS->>DB: SELECT from TbItems (active)
    DB-->>IS: item (name, price, image)
    CS->>CS: read cookie Cart_userId, add line or increase qty
    CS-->>M: Set-Cookie Cart_userId (HttpOnly JSON, 10 days)
    OC-->>M: 302 to Home

    M->>OC: POST /Order/UpdateQty (itemId, quantity, antiforgery token)
    alt quantity is 0 or less
        OC->>CS: Delete(itemId, userId)
    else
        OC->>CS: UpdateQuantity(itemId, quantity, userId)
    end
    CS-->>M: Set-Cookie with recalculated totals
    OC-->>M: JSON success
```

### 6. Checkout and order creation (order creation is not payment)

```mermaid
sequenceDiagram
    actor M as Member
    participant OC as OrderController
    participant CS as CartService
    participant SIS as SalesInvoiceService
    participant DB as SQL Server
    participant ST as Stripe

    M->>OC: GET /Order/Checkout
    OC-->>M: form prefilled from the user's profile
    M->>OC: POST /Order/PlaceOrder (name, phone, city, address, notes)
    OC->>CS: SaveOrderAsync(cart, form, userId)
    CS->>SIS: SaveAsync(invoice, lines)
    SIS->>DB: BEGIN TRAN, INSERT TbSalesInvoices (Pending/Pending), INSERT TbSalesInvoiceItems, COMMIT
    Note over DB: The order now exists as Pending.<br/>Nothing has been paid.
    OC->>CS: ClearCart(userId)
    OC->>ST: SessionService.Create(line items, success and cancel URLs)
    alt Stripe keys configured
        ST-->>OC: session id and url
        OC->>SIS: store SessionId
        OC-->>M: 303 redirect to the Stripe Checkout page
        M->>ST: pays on Stripe's hosted page
        ST-->>M: redirect to /Order/OrderSuccess?id=N
        M->>OC: GET /Order/OrderSuccess?id=N
        OC->>ST: SessionService.Get(SessionId)
        OC->>SIS: if paid, set status Approved/Approved and store PaymentIntentId
    else Keys empty (current state)
        ST-->>OC: StripeException (empty API key)
        OC-->>M: HTTP 500 error page. The order stays Pending,<br/>the cart cookie is not cleared, SessionId stays NULL
    end
```

The full cart and order lifecycle, including admin order handling, is in [`docs/architecture/SHOPPING_AND_ORDER_FLOW.md`](docs/architecture/SHOPPING_AND_ORDER_FLOW.md).

### 7. Admin product management

`Areas/Admin/ItemController.Save` handles both create and edit:

- **Create (`Id == 0`):** uploads the file if there is one, otherwise sets `ImageName = "x.png"`, then inserts the product.
- **Edit:** maps the posted product onto the stored row with Mapster (`Adapt`). If a new file was uploaded, it replaces the old one.
- **Both:** the save then adds the main image as a `TbItemImages` row and marks it as the default.

Delete is a soft delete: it sets `CurrentState = 0` and removes the product's gallery rows and image files.

### 8. Product image upload and default image selection

```mermaid
sequenceDiagram
    actor A as Admin
    participant IIC as Admin ItemImagesController
    participant FS as FileService
    participant IIS as ItemImagesService
    participant DB as SQL Server

    A->>IIC: POST /Admin/ItemImages/Upload (itemId, files)
    IIC->>FS: UploadImagesAsync(files, "Items")
    FS-->>IIC: new names (Guid v7 + original extension), saved in wwwroot/Uploads/Items
    IIC->>IIS: SaveAsync(itemId, names)
    IIS->>DB: INSERT TbItemImages (IsDefault = 0)
    A->>IIC: POST /Admin/ItemImages/SetDefault (imageId, itemId)
    IIC->>IIS: SetDefaultAsync(imageId, itemId)
    IIS->>DB: set IsDefault on the chosen row only, copy its name to TbItems.ImageName
```

Deleting the default image promotes another image to default, or falls back to `x.png` if none are left.

---

## Demo environment

The demo data was added by the idempotent script [`scripts/seed/LapShop_DemoSeed.sql`](scripts/seed/LapShop_DemoSeed.sql). It only inserts rows that are missing, matched on natural keys. It refuses to run unless the database is `LapShop` and the admin account exists. A second run added nothing.

| Data | Count |
|---|---:|
| Brand categories | 5 |
| Item types | 6 |
| Operating systems | 3 |
| Products | 31 |
| Product gallery images | 85 |
| Total product and category images verified | 90 |

| Brand (category) | Products |
|---|---:|
| Dell | 17 |
| Alienware | 10 |
| ASUS ROG | 2 |
| HP | 1 |
| Huawei | 1 |

- Product prices range from **$279 to $3,199**.
- Item types: Gaming, Ultrabook, Creator, Business, Everyday, Chromebook. Operating systems: Windows 11 Home, Windows 11 Pro, ChromeOS.
- Products were chosen to match the **laptop photos that were available**. Most are Dell and Alienware; there are no Apple, Lenovo, Acer or MSI products, because no product photos existed for those brands. The catalog does **not** represent every major laptop brand.
- There is **no stock quantity** in the application or database, so the seed sets none and stock is not tracked.
- Demo accounts: one admin and members 1–10 are seeded by the EF Core migrations; members 1–5 were used for testing. **Passwords are not stored in this repository or its documentation.**

Details: [product seeding report](docs/testing/LapShop_Product_Seeding_Report.md), [image mapping report](docs/testing/LapShop_Image_Mapping_Report.md), [image inventory (CSV)](docs/testing/LapShop_Image_Inventory.csv), [demo guide](docs/testing/LapShop_Demo_Guide.md).

---

## Screenshots

Captured with headless Microsoft Edge against the local app while signed out, using the seeded demo data.

**Home page hero:** the slider with five slides loaded from the `TbSlider` table, above the category tiles.

![LapShop home page with the hero slider showing the Unleash Your Potential slide](docs/screenshots/storefront-home-slider.png)

**Home page:** category tiles (the first four home-page categories) and the latest-arrivals section.

![LapShop storefront home page with category tiles and latest arrivals](docs/screenshots/storefront-home.png)

**All laptops:** the product list showing the 31 seeded products.

![LapShop product list page showing 31 laptops](docs/screenshots/catalog-all-laptops.png)

**Product details:** gallery with thumbnails, description, specification table and related laptops.

![LapShop product details page with image gallery and specifications](docs/screenshots/product-details-gallery.png)

**Customer messages:** sample feedback from the demo member accounts, loaded from the `TbReviews` table.

![LapShop customer messages page listing feedback from demo members](docs/screenshots/customer-messages.png)

Screenshots that would still help, and do not exist yet: the cart with quantities, the checkout form, **My orders**, the admin product list, and the admin image-gallery page.

---

## Setup and installation

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Developer or Express edition; the default connection string targets the local default instance `.` with Windows authentication)
- The EF Core CLI, if you will create the database from migrations: `dotnet tool install --global dotnet-ef`
- Optional: `sqlcmd`, to run the demo seed script

### 1. Clone
=======
# LapShop – E-Commerce Web Application

An online store built with **ASP.NET Core 9 MVC**, **Entity Framework Core**, **SQL Server** and **Stripe Checkout**. Customers browse products, fill a cart, pay and track orders; administrators manage the catalog, site content, orders and users.

![.NET](https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927)
![Stripe](https://img.shields.io/badge/Payments-Stripe-635BFF?logo=stripe&logoColor=white)

<!-- SCREENSHOTS -->

## Features

**Customers**
- Home page with sliders, product groups and category links
- Product listing by category, details, image gallery and related items
- Product reviews
- Shopping cart with quantity updates
- Checkout with delivery details and Stripe payment
- Order history and order details
- Registration with email confirmation, and password reset

**Administrators**
- Categories, products and product images
- Order management
- Content pages, sliders and store settings
- User management

## Pages

| Page | Route | Access |
|---|---|---|
| Home | `/` | Everyone |
| Products | `/Item/List` | Everyone |
| Cart | `/Order/Cart` | See app navigation |
| My orders | `/Order/MyOrders` | Signed in |
| Admin dashboard | `/Admin` | Admin |
| Product management | `/Admin/Item/List` | Admin |
| Categories | `/Admin/Category/List` | Admin |
| Orders | `/Admin/Order/List` | Admin |

## Checkout flow

```mermaid
sequenceDiagram
    participant C as Customer
    participant A as LapShop
    participant DB as SQL Server
    participant S as Stripe
    C->>A: Submit delivery details
    A->>DB: Save invoice as pending
    A->>S: Create Checkout session
    S-->>C: Hosted payment page
    C->>A: Return to success page
    A->>S: Check payment status
    A->>DB: Update order and payment status
```

## Tech stack

| Area | Technology |
|---|---|
| Backend | C#, .NET 9, ASP.NET Core MVC |
| Data | Entity Framework Core 9, SQL Server, migrations |
| Security | ASP.NET Core Identity, role-based authorization |
| Payments | Stripe.net |
| Libraries | Mapster, FluentValidation, Newtonsoft.Json, CKEditor |
| Frontend | Razor views, HTML, CSS, JavaScript |

## Architecture

A single MVC project organized by responsibility:

```text
LapShop.MVC/
  Areas/Admin/      Administration controllers and views
  ApiControllers/   JSON endpoints for items and settings
  Controllers/      Storefront and account flows
  Services/         Catalog, cart, invoice, review and email logic
  Persistance/      DbContext and entity configurations
  Models/           Entities
  Contracts/        Requests, responses and validators
  ViewModels/       Page models
  Migrations/       EF Core migrations
```

**Patterns used:** service layer with interfaces, dependency injection, view models and object mapping.

## Getting started

**You need:** .NET 9 SDK, SQL Server, a Stripe test account and an SMTP account.
>>>>>>> origin/main

```bash
git clone https://github.com/mohammedabdelaleem/LapShop.MVC.git
cd LapShop.MVC
<<<<<<< HEAD
```

### 2. Configure the connection string

The app reads `ConnectionStrings:constr` (see `DependencyInjection.AddDatabaseConfig`). The value in `LapShop.MVC/appsettings.json` is:

```json
"ConnectionStrings": {
  "constr": "Server=.;Database=LapShop;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

If your SQL Server instance is different, override the value locally rather than committing it. You can use user-secrets, which the project supports through `UserSecretsId` and the Development environment loads:

```bash
dotnet user-secrets set "ConnectionStrings:constr" "<your connection string>" --project LapShop.MVC
```

You can also set the environment variable `ConnectionStrings__constr`.

### 3. Create the database

The schema, the four SQL views, the two roles, and the seeded admin and member accounts all come from the EF Core migrations in `LapShop.MVC/Migrations`:

```bash
dotnet ef database update --project LapShop.MVC
```

The seeded accounts have password hashes but no plaintext passwords in the repository. On a fresh database, either get the demo passwords from the maintainer or register a new account (it gets the Member role). Note that `SignIn.RequireConfirmedEmail` is enabled and the app has no email-confirmation flow, so a newly registered account is signed in once but may be refused at later sign-ins. See the [security review](docs/architecture/SECURITY_REVIEW.md).

### 4. (Optional) Load the demo catalog

```bash
sqlcmd -S . -E -C -d LapShop -b -i scripts/seed/LapShop_DemoSeed.sql
```

The script expects the referenced image files to exist in `LapShop.MVC/wwwroot/Uploads/Items` and `wwwroot/Uploads/Categories`.

### 5. Run

```bash
cd LapShop.MVC
dotnet run --launch-profile https
```

Open **https://localhost:7128**; the HTTP profile is `http://localhost:5120`. The admin area is at `/Admin`. Trust the ASP.NET Core development certificate first if needed: `dotnet dev-certs https --trust`.

### Configure Stripe test keys (optional)

The keys are bound from the `StripeKeys` configuration section. `Program.cs` sets `StripeConfiguration.ApiKey` from `StripeKeys:SecretKey` at startup. Use Stripe **test-mode** keys and keep them out of source control:

```bash
dotnet user-secrets set "StripeKeys:SecretKey" "sk_test_..." --project LapShop.MVC
dotnet user-secrets set "StripeKeys:PublishableKey" "pk_test_..." --project LapShop.MVC
```

You can also use the environment variables `StripeKeys__SecretKey` and `StripeKeys__PublishableKey`. The checkout success and cancel URLs are hardcoded to `https://localhost:7128/`, so run the `https` profile on that port. This configuration has **not** been tested with real keys.

### Email (optional)

Password-reset emails use the `EmailSettings` section (`From`, `SmtpServer`, `Port`, `Username`, `Password`). Supply these through user-secrets or environment variables if you need that feature; never commit them.

---

## Testing and verification

These results come from the manual verification run recorded in [`docs/testing/LapShop_Feature_Verification_Report.md`](docs/testing/LapShop_Feature_Verification_Report.md).

| Check | Result |
|---|---|
| `dotnet build` | 0 errors; 97 warnings, all of which were there before |
| Automated tests | **None.** The solution has no test project, so no automated tests were run. |
| Home page, product list, all 31 product pages, all 5 category pages | All load (HTTP 200) |
| Product and category images | All 90 load correctly |
| Admin product operations (create with upload, edit, gallery upload, set default, delete) | Done on a temporary product. Seeded products were confirmed unchanged afterwards. |
| Members 1–5, each in an independent session | Browse, add to cart, change quantity, remove, checkout page: all passed |
| Orders | Each member created one order with the correct items and totals |
| Order access | Members cannot open each other's orders (404); **My orders** lists only their own |
| Cart isolation | Verified, including two members one after the other in the same browser |
| Persistence | Data was intact after restarting the application |
| Payment | Not tested: Stripe keys are empty |

**How these checks were run:** the Chrome browser extension was unavailable, so sign-in and click-through flows were run as **scripted HTTP requests** (curl with one cookie jar per account and real antiforgery tokens) against the same pages and forms the browser uses. Results were checked with SQL queries and headless Edge screenshots. These were manual, one-off checks. They are **not** automated integration tests or end-to-end browser tests, and they are not in the repository as a runnable suite.

---

## Known limitations

These issues exist in the current code and **have not been fixed**.

1. **Stripe payment.** The Stripe keys are empty. Placing an order saves it as `Pending`, but continuing to payment ends on an error page. The cart is not cleared, so retrying creates another order. No payment was attempted.
2. **Product editing.** Editing an existing product can erase its description, because the admin edit form has no Description field. Each edit also adds a duplicate gallery image. Replacing the image deletes the old file but keeps its gallery rows, which then show as broken thumbnails. Until this is fixed, only edit products created during the demo.
3. **Category pagination.** Category pages show at most 10 products (Dell shows 10 of 17), while the **Laptops** page shows all 31.
4. **Login validation.** Submitting the login form with an empty password can produce an error page. The FluentValidation validators are not registered, so a null password reaches `PasswordSignInAsync`.
5. **Home page.** The home-page slider and site settings are empty (no rows in `TbSlider` and `TbSettings`). Only 4 categories appear on the home page, so Huawei has no home-page tile.
6. **Category CRUD.** Creating, editing and deleting categories have not been tested.

The code inspection for this documentation also found security issues: anonymous write endpoints in `api/Items`, a role field that registration accepts from any user, cart prices taken from a client cookie, a missing ownership check in `OrderSuccess`, and others. They are listed with suggested fixes in [`docs/architecture/SECURITY_REVIEW.md`](docs/architecture/SECURITY_REVIEW.md).

---

## Future improvements

These are **planned or suggested work, not completed features.**

- Configure Stripe test keys, complete the payment flow end to end, and add a Stripe webhook so payment status does not depend on the user returning to the success page.
- Make checkout idempotent (for example, one pending order per cart) and read the domain for the success and cancel URLs from configuration.
- Fix product editing: keep the description, stop adding duplicate gallery rows, and handle image replacement consistently.
- Add pagination to category pages and the product list.
- Register the FluentValidation validators and improve error handling (no swallowed exceptions in `CartService`, `ItemImagesService`).
- Fix the security findings in [`SECURITY_REVIEW.md`](docs/architecture/SECURITY_REVIEW.md).
- Add automated unit and integration tests, starting with the cart, checkout and order ownership.
- Populate the home-page slider and site settings.
- Test category create, edit and delete.

---

## Further documentation

| Document | Contents |
|---|---|
| [System architecture](docs/architecture/SYSTEM_ARCHITECTURE.md) | Project structure, request lifecycle, design decisions |
| [Database design](docs/architecture/DATABASE_DESIGN.md) | Entities, relationships, views, constraints |
| [Shopping and order flow](docs/architecture/SHOPPING_AND_ORDER_FLOW.md) | Cart lifecycle, checkout, Stripe, admin order handling |
| [Security review](docs/architecture/SECURITY_REVIEW.md) | Authentication, authorization, ownership checks, secrets, findings |
| [Seeding analysis](docs/testing/LapShop_Seeding_Analysis.md) | How the demo data was planned |
| [Product seeding report](docs/testing/LapShop_Product_Seeding_Report.md) | The full seeded catalog |
| [Image mapping report](docs/testing/LapShop_Image_Mapping_Report.md) | Which images were used and why |
| [Feature verification report](docs/testing/LapShop_Feature_Verification_Report.md) | What was tested and the results |
| [Demo guide](docs/testing/LapShop_Demo_Guide.md) | A step-by-step demo script |
=======

dotnet user-secrets set "ConnectionStrings:constr" "Server=.;Database=LapShop;Trusted_Connection=True;TrustServerCertificate=True;" --project LapShop.MVC
dotnet user-secrets set "StripeKeys:SecretKey" "<stripe-test-secret-key>" --project LapShop.MVC
dotnet user-secrets set "StripeKeys:PublishableKey" "<stripe-test-publishable-key>" --project LapShop.MVC
dotnet user-secrets set "EmailSettings:From" "<sender-email>" --project LapShop.MVC
dotnet user-secrets set "EmailSettings:Username" "<smtp-username>" --project LapShop.MVC
dotnet user-secrets set "EmailSettings:Password" "<smtp-app-password>" --project LapShop.MVC

dotnet tool install --global dotnet-ef
dotnet ef database update --project LapShop.MVC
dotnet run --project LapShop.MVC --launch-profile https
```

Open `https://localhost:7128`. Stripe returns to this address after payment.

## Roadmap

- Stripe webhooks and configurable return URLs
- Stronger authorization and input validation
- Server-side cart
- Automated tests
- Public deployment

## Author

**Mohammed Abdelaleem** · [GitHub](https://github.com/mohammedabdelaleem) · [LinkedIn](https://www.linkedin.com/in/mohammed-abd-el-aleem-b100992a3/) · mohammedabdelaleem20@gmail.com
>>>>>>> origin/main
