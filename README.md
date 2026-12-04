# LapShop — E-Commerce MVC Application

LapShop is an ASP.NET Core MVC e-commerce application for browsing a product catalog, managing a shopping cart, and placing orders. It includes customer account flows, an administrative area for maintaining store content and catalog data, and Stripe Checkout integration.

The project brings common store operations into one application: shoppers browse items and categories, review item details, add products to a cart, and place an order; administrators maintain catalog, content, and order records.

> **Project status:** The repository contains application source and EF Core migrations. No verified public demo, deployment configuration, automated test project, or screenshot of the running app was found. Payment and email flows need local credentials and configuration.

## Features

### Storefront and customer accounts

- Storefront home page with product groups, category links, and sliders.
- Browse products, filter by category, view item details, images, and related items.
- Register and sign in using ASP.NET Core Identity; the app requires confirmed email for sign-in.
- Add products to the cart, update quantities, remove items, and review the cart.
- Provide delivery details and place an order; the application stores sales invoices and invoice line items.
- View personal orders and order details.
- Submit product reviews through a dedicated review controller/service.

The cart is serialized into a per-user browser cookie. It is temporary cart storage; placed orders and invoice items are saved to the database.

### Administration

The `Areas/Admin` section contains controllers for:

- Categories, items, and item images.
- Orders.
- Pages and sliders.
- Store settings.
- User management.

The application also registers services for item types, operating systems, reviews, and sales invoices. Verify the role setup in a local database before using the administrative area; this README does not provide or assume default administrator credentials.

### Order and payment workflow

1. A signed-in customer reviews their cart and enters checkout details.
2. LapShop saves a pending sales invoice and its line items, then creates a Stripe Checkout session in **USD**.
3. The customer is redirected to Stripe to pay.
4. On return to the success route, the application retrieves the Stripe Checkout session and updates invoice payment/order statuses when Stripe reports the session as paid.
5. Customers can review their orders after placement; administrators have an order management area.

**Payment setup limitation:** The success and cancel URLs are currently built from a hard-coded `https://localhost:7128/` base URL. There is no Stripe webhook handler in the inspected code. Update the callback base URL and test the complete payment flow in your own environment before using a deployment. Because the order is saved before payment and the cart is cleared during order creation, confirm how abandoned or failed payments should be handled for your intended use.

## Technology stack

- **Platform:** C#, .NET 9, ASP.NET Core MVC
- **Data:** Entity Framework Core 9, SQL Server, EF Core migrations
- **Accounts:** ASP.NET Core Identity with cookie authentication
- **Payments:** Stripe.net
- **Application libraries:** Mapster, FluentValidation, Newtonsoft.Json, CKEditor
- **Web UI:** Razor views and the static frontend/admin assets under `wwwroot`

The code is organized as one MVC web project in the `LapShop.sln` solution. Within that project, controllers, services, persistence, models, view models, contracts, and mapping configuration divide the responsibilities. EF Core uses SQL Server through `AppDBContext`; service interfaces are registered through the project's dependency-injection extension.

## Project structure

```text
LapShop.sln
LapShop.MVC/
  ApiControllers/       JSON-oriented item and settings controllers
  Areas/Admin/          Store administration controllers and views
  Controllers/          Storefront, account, item, order, page, and review flows
  Contracts/            Service contracts
  Migrations/           EF Core database migrations
  Models/               Application and persistence models
  Persistance/          AppDBContext and persistence configuration
  Services/             Catalog, cart, invoice, review, email, and related services
  ViewModels/            MVC request and page models
  Views/                 Razor views
  wwwroot/               Static assets, libraries, and uploads
```

## Prerequisites

- .NET 9 SDK
- SQL Server (local SQL Server, LocalDB, or another SQL Server instance)
- EF Core CLI (`dotnet-ef`) for database migrations
- Stripe account and API secret key to exercise checkout
- SMTP account to exercise email confirmation and other email-based flows

Install the matching EF Core CLI version if it is not already available:

```bash
dotnet tool install --global dotnet-ef --version 9.0.7
```

## Configuration

The checked-in `LapShop.MVC/appsettings.json` contains a machine-specific SQL Server connection string and blank Stripe/email credentials. Replace the local database value for your environment and keep real secrets outside source control.

The MVC project defines a .NET User Secrets ID. Configure local values from the repository root:

```bash
dotnet user-secrets set "ConnectionStrings:constr" "Server=.;Database=LapShop;Trusted_Connection=True;TrustServerCertificate=True;" --project LapShop.MVC/LapShop.MVC.csproj
dotnet user-secrets set "StripeKeys:SecretKey" "<your-stripe-test-secret-key>" --project LapShop.MVC/LapShop.MVC.csproj
dotnet user-secrets set "StripeKeys:PublishableKey" "<your-stripe-test-publishable-key>" --project LapShop.MVC/LapShop.MVC.csproj
dotnet user-secrets set "EmailSettings:From" "<sender-email>" --project LapShop.MVC/LapShop.MVC.csproj
dotnet user-secrets set "EmailSettings:SmtpServer" "smtp.gmail.com" --project LapShop.MVC/LapShop.MVC.csproj
dotnet user-secrets set "EmailSettings:Port" "587" --project LapShop.MVC/LapShop.MVC.csproj
dotnet user-secrets set "EmailSettings:Username" "<smtp-username>" --project LapShop.MVC/LapShop.MVC.csproj
dotnet user-secrets set "EmailSettings:Password" "<smtp-password-or-app-password>" --project LapShop.MVC/LapShop.MVC.csproj
```

Use a connection string appropriate for your SQL Server. For hosted environments, store connection strings and API/SMTP secrets in the hosting platform's secret store. Environment variables can use double underscores instead of colons, such as `ConnectionStrings__constr` and `StripeKeys__SecretKey`.

## Database and migrations

EF Core migrations are included in `LapShop.MVC/Migrations`. From the solution root, configure the database connection and apply the migrations:

```bash
dotnet ef database update --project LapShop.MVC/LapShop.MVC.csproj --startup-project LapShop.MVC/LapShop.MVC.csproj
```

To add a migration after a model change:

```bash
dotnet ef migrations add <MigrationName> --project LapShop.MVC/LapShop.MVC.csproj --startup-project LapShop.MVC/LapShop.MVC.csproj
```

## Run locally

From the repository root:

```bash
dotnet restore LapShop.sln
dotnet run --project LapShop.MVC/LapShop.MVC.csproj
```

The checked-in Development launch settings use:

- `http://localhost:5120`
- `https://localhost:7128`

Open the URL printed by `dotnet run`. Database connectivity is required for catalog and account features. Stripe and SMTP credentials are required to exercise their respective integrations.

## Screenshots

The repository includes product and application assets, but no verified screenshots of the running application. Add screenshots captured from the running app here:

```text
<!-- Replace these placeholders with genuine screenshots before publishing. -->
![Storefront and product catalog](docs/images/storefront.png)
![Product details and shopping cart](docs/images/product-cart.png)
![Admin catalog or order management](docs/images/admin-management.png)
```

## API and documentation

The project contains `ApiControllers` for item and settings data. No Swagger/OpenAPI setup or API reference was found in the project configuration and startup code. The available route shapes and request contracts should be documented here if these endpoints are intended for external consumers.

## Testing

No automated test project or test instructions were found in the repository. A solution build can be run with:

```bash
dotnet build LapShop.sln
```

## Deployment and demo

No deployment manifests, CI/CD workflow, or verified public demo URL were found. Add a demo link only after confirming that the deployed application is accessible and its integrations are configured.

## Security and known limitations

- Never commit Stripe, SMTP, or database credentials. The checked-in database server name is specific to a local machine and should be replaced with a safe placeholder or non-secret local value in the repository configuration.
- The Stripe success/cancel URLs are hard-coded to localhost, and payment confirmation currently occurs when the customer returns to the success route; there is no webhook handler in the inspected code.
- The cart is serialized in a browser cookie. Review its integrity protections and the trust placed in client-held cart values before using this flow in a production deployment.
- Orders are created and the cart is cleared before the Stripe payment step. Define and test behavior for canceled or incomplete payments before treating checkout as production-ready.
- This README describes the inspected implementation; it does not claim production readiness or a completed security review.

## Author

**Mohammed Abdelaleem** — [GitHub profile](https://github.com/mohammedabdelaleem)

Add a verified LinkedIn profile URL here if you want recruiters to contact you there.
