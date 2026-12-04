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

```bash
git clone https://github.com/mohammedabdelaleem/LapShop.MVC.git
cd LapShop.MVC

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
