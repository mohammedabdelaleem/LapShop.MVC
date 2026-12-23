# LapShop: System Architecture

This document describes the architecture as it exists in the source code. It makes no claim to follow a named pattern such as Clean or Onion Architecture.

[← Back to README](../../README.md)

## 1. Solution layout

`LapShop.sln` contains one project:

| Project | SDK | Target |
|---|---|---|
| `LapShop.MVC/LapShop.MVC.csproj` | `Microsoft.NET.Sdk.Web` | `net9.0` (`Nullable` disabled, `ImplicitUsings` enabled, `UserSecretsId` set) |

There is no class library, no test project and no separate API project. All layers live in folders inside `LapShop.MVC`:

```text
LapShop.MVC/
├── Program.cs                 # middleware pipeline, Stripe API key
├── DependencyInjection.cs     # AddDependencies(): MVC, Identity, DbContext, Mapster, options, services
├── GlobalUsings.cs
├── Abstractions/Consts/       # DefaultRoles, DefaultUsers, SharedData (status strings, cart key), StripeKeys, RegexPatterns
├── ApiControllers/            # ItemsController (api/Items), SettingController (api/Setting)
├── Areas/Admin/
│   ├── Controllers/           # Home, Item, ItemImages, Category, Order, User, Page, Slider, Settings
│   └── Views/                 # admin Razor views, admin _Layout
├── Contracts/                 # response records (ItemResponse, CategoryResponse, ...) and Auth requests
├── Controllers/               # Home, Item, Order, Auth, Page, Review
├── Design/LapShop.drawio
├── Extensions/                # ClaimsPrincipal.GetUserId(), money formatting
├── Mapping/                   # Mapster configuration (scanned at startup)
├── Migrations/                # EF Core migrations + raw SQL for views
├── Models/                    # entities, view entities, Identity types, ShoppingCart
├── Persistance/
│   ├── AppDBContext.cs
│   └── EntitiesConfigurations/  # seed data for users, roles, user-roles
├── Resources/                 # ResAdmin.resx, ResGeneral.resx
├── Services/                  # I*Service interfaces + implementations
├── ViewComponents/            # CartSummary, SiteBrand, SiteBanner, SiteFooter
├── ViewModels/
├── Views/                     # storefront Razor views, _ShopLayout
└── wwwroot/                   # css, js, lib (Bootstrap 5, jQuery), Admin template, Uploads/
```

## 2. Layers and responsibilities

```mermaid
flowchart TB
    subgraph Presentation
        C["Controllers<br/>(storefront)"]
        AC["Areas/Admin/Controllers"]
        API["ApiControllers"]
        V["Razor Views + View Components"]
    end
    subgraph Application["Services (business + data access)"]
        IS["ItemService / ItemImagesService"]
        CS["CartService"]
        SIS["SalesInvoiceService / SalesInvoiceItemsService"]
        CAT["CategoryService / ItemTypeService / OsService"]
        FS["FileService"]
        OTH["PageService / SliderService / SettingsService / ReviewService / EmailService"]
    end
    subgraph Persistence
        CTX["AppDBContext<br/>IdentityDbContext of ApplicationUser"]
    end
    SQL[("SQL Server")]
    DISK["wwwroot/Uploads"]
    COOKIE["Cart cookie"]

    C --> IS & CS & SIS & CAT
    AC --> IS & CAT & SIS & FS & OTH
    API --> IS & OTH
    C --> V
    AC --> V
    IS & SIS & CAT & OTH --> CTX
    CS --> IS
    CS --> SIS
    CS --> COOKIE
    FS --> DISK
    CTX --> SQL
```

| Layer | What it actually does |
|---|---|
| **Controllers** | Bind form or query input, call services, choose a view, JSON or a redirect. Some business logic lives here: `OrderController.PlaceOrder` builds the Stripe session, and `Admin/ItemController.Save` decides how images are handled. `OrderController` also injects `AppDBContext` directly for `OrderSuccess`. |
| **Services** | One interface and one class per area, registered as **scoped** in `DependencyInjection.cs`. `EmailService` is transient. Services use `AppDBContext` directly, with no repository or unit-of-work abstraction. Read queries usually go through SQL views and Mapster `ProjectToType<T>()`. |
| **Persistence** | `AppDBContext` holds the `DbSet`s for tables and keyless views, the Fluent API configuration, and the seed data applied from `EntitiesConfigurations`. |
| **Views** | Razor views with two layouts: the storefront `_ShopLayout` (Bootstrap 5.3.3) and the admin `_Layout` (Bootstrap 4 template). View components render the cart badge and site branding. |

## 3. Startup configuration

`Program.cs` calls `builder.Services.AddDependencies(builder.Configuration)`, which registers:

| Registration | Details |
|---|---|
| `AddControllersWithViews()`, `AddRazorPages().AddRazorRuntimeCompilation()` | MVC with runtime view compilation |
| `AddSession()`, `AddDistributedMemoryCache()`, `AddHttpContextAccessor()` | Session is registered and enabled, but no code reads or writes session values; the cart uses cookies |
| `AddDbContext<AppDBContext>(UseSqlServer(constr))` | Connection string `ConnectionStrings:constr`. Startup throws if it is missing. |
| `AddIdentity<ApplicationUser, ApplicationRole>()` | `RequireUniqueEmail = true`, `RequireConfirmedEmail = true`, EF stores, default token providers |
| `ConfigureApplicationCookie` | Cookie name `Cookie`, HttpOnly, 800-minute sliding expiry, `LoginPath = /Auth/Login`, `AccessDeniedPath = /Auth/AccessDenied` |
| `TypeAdapterConfig.GlobalSettings.Scan(...)` + `IMapper` singleton | Mapster |
| `Configure<StripeKeys>(...)` | Binds the `StripeKeys` section |
| `AddOptions<EmailSettings>().ValidateDataAnnotations().ValidateOnStart()` | The class has no data annotations, so empty values pass validation |
| 13 scoped services + `IEmailService` transient | See `DependencyInjection.cs` |

Middleware order in `Program.cs`:

```text
UseExceptionHandler("/Home/Error") + UseHsts()   (non-Development only)
UseHttpsRedirection
UseStaticFiles
UseRouting
StripeConfiguration.ApiKey = StripeKeys:SecretKey   (global static, set once)
UseAuthentication
UseAuthorization
UseSession
MapControllerRoute "admin":   {area:exists}/{controller=Home}/{action=Index}/{id?}
MapControllerRoute "default": {controller=Home}/{action=Index}/{id?}
```

## 4. Request lifecycle

```mermaid
sequenceDiagram
    participant B as Browser
    participant K as Kestrel + middleware
    participant ID as Identity cookie auth
    participant R as Routing / Authorization
    participant C as Controller
    participant S as Service
    participant EF as AppDBContext (EF Core)
    participant DB as SQL Server
    participant V as Razor view

    B->>K: HTTPS request
    K->>K: HTTPS redirect, static files short-circuit
    K->>ID: UseAuthentication: read "Cookie", build ClaimsPrincipal
    ID->>R: match route, evaluate Authorize attributes and the Admin role
    alt not signed in
        R-->>B: 302 /Auth/Login?ReturnUrl=...
    else signed in without the role
        R-->>B: 302 /Auth/AccessDenied
    else allowed
        R->>C: action (model binding, antiforgery if attributed)
        C->>S: service call (userId from ClaimTypes.NameIdentifier)
        S->>EF: LINQ query / tracked entity changes
        EF->>DB: SQL (SELECT from views or tables, INSERT/UPDATE)
        DB-->>EF: rows
        EF-->>S: entities / projected records
        S-->>C: result
        C->>V: View(model) or Json(...) or Redirect
        V-->>B: HTML / JSON / 302 / 303
    end
```

How EF Core talks to SQL Server:

- Tables are configured in `AppDBContext.OnModelCreating` with Fluent API and data annotations on the entities.
- Four **keyless view entities** (`VwItem`, `VwItemCategory`, `VwItemsOutOfInvoice`, `VwSalesInvoice`) map to SQL views created with raw SQL in the `addViews` migration. Read-heavy pages query these views. For example, `ItemService.GetAllItemsDataAsync` queries `VwItems`, which joins categories, item types and operating systems.
- Writes go through tracked entities and `SaveChangesAsync`. `SalesInvoiceService.SaveAsync` wraps the invoice and its line items in an explicit `BeginTransactionAsync`.
- A model-wide convention changes every cascading foreign key to `Restrict`, so deleting a parent row never cascades in the database. The app soft-deletes instead.

How Identity handles authentication and roles:

- `ApplicationUser : IdentityUser` adds `FirstName`, `LastName`, `City`, `Address` and `IsDisabled`. `ApplicationRole : IdentityRole` adds `IsDefault` and `IsDeleted`.
- `AppDBContext` inherits `IdentityDbContext<ApplicationUser>`, which uses the default `IdentityRole` type. `ApplicationRole` is therefore stored as a derived type in `AspNetRoles`, in a table-per-hierarchy layout with a `Discriminator` column.
- Roles `Admin` and `Member`, one admin user, ten member users and their role links are seeded with `HasData`. The constants are in `Abstractions/Consts/DefaultRoles.cs` and `DefaultUsers.cs`.
- On sign-in, Identity issues the `Cookie` authentication cookie containing the user's id, name and role claims. Controllers read the user id with `User.GetUserId()`, which reads `ClaimTypes.NameIdentifier`.

## 5. Static files and uploads

- Uploaded images are written by `FileService.UploadImageAsync` to `wwwroot/Uploads/<Folder>/<Guid v7><original extension>`. Only the file name is stored in the database.
- Views build URLs such as `~/Uploads/Items/<name>` and `~/Uploads/Categories/<name>`. `x.png` is the placeholder used when there is no image.
- Folders in use: `Items`, `Categories`, `Sliders`, `Settings`, `Pages` and others under `wwwroot/Uploads`.

## 6. Important design decisions (as found in code)

| Decision | Consequence |
|---|---|
| **The cart lives in a cookie**, keyed per user (`Cart_<userId>`), as JSON | No database table for carts. Carts are per browser and per user, and expire after 10 days. The cookie holds item names and **prices**, which are later used to create the order. See the [security review](SECURITY_REVIEW.md). |
| **The order is saved before payment** | An order exists as `Pending` even if the Stripe call fails or the user abandons payment. |
| **Payment status updates only on the success redirect** | There is no Stripe webhook. If the user never returns to `/Order/OrderSuccess`, the order stays `Pending`. |
| **Categories act as brands** | There is no Brand entity. `ShowInHomePage` controls which categories can appear on the home page. |
| **Soft delete through `CurrentState`** | Products and categories are never hard-deleted by the UI. Read queries filter on `CurrentState`. |
| **Main image denormalised into `TbItems.ImageName`** | Lists need no join to `TbItemImages`. `SetDefaultAsync` keeps the two in step. |
| **SQL views for read models** | List queries are simple projections. A product whose category row is missing would not appear, because `VwItems` uses an inner join to `TbCategories`. |
| **Services use the DbContext directly** | Less indirection, but services are hard to unit-test without a database. |
| **The Stripe API key is a global static** | It is set once at startup from configuration. Changing keys requires a restart. |

## 7. Other features present in code

These are implemented but were not part of the verification run:

- **Admin content:** `PageController` (CKEditor pages), `SliderController`, `SettingsController`, and the `TbPages`, `TbSlider` and `TbSettings` tables.
- **Contact form:** `PageController.SendReview` saves a `TbReview` row; `ReviewController.Index` lists them.
- **Admin users:** `UserController` lists users, toggles a role and locks or unlocks accounts.
- **Purchasing tables:** `TbSuppliers`, `TbPurchaseInvoices`, `TbPurchaseInvoiceItems`, `TbItemDiscount`, `TbCashTransacion` and `TbBusinessInfo` exist in the model and migrations. No controller in the current code manages them.
