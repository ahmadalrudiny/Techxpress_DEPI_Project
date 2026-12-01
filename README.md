# TechXpress - Electronics E-Commerce Store

Graduation project - Digital Egypt Pioneers Initiative (DEPI) - Full Stack .NET Track

## Team

- Ahmed Alaa El-Din Ahmed
- Alaa Essam
- Yostina Osama
- Wesam Ashraf
- Awad Karim

## Overview
TechXpress is an e-commerce website for electronics that supports three roles:
- **Customer**: browse products, add items to the cart, manage a wishlist, review purchased products, complete orders, pay via Stripe, **top up the wallet at any time** and use its balance for purchases, **retry a payment** from the order history, and view the profile
- **Vendor**: manage their own products, submit a vendor application, follow their store orders (My Store Orders), **ship their own orders** (processing → shipped with the shipping company and tracking number → delivery confirmation), view earnings, and request a payout
- **Admin**: manage products, categories, orders, vendors, payout requests and contact messages, and manage users (activate/suspend)
- **Vendor Dashboard**: a single page that combines wallet balance, total sales (only paid, shipped and delivered orders are counted — unpaid and cancelled orders are excluded), product count, orders awaiting shipment, and the latest orders, products and financial transactions, using a dark design that matches the admin panel with a unified sidebar across all vendor pages
- **Vendor Payout History**: the vendor sees the status of their request (Under Review / Approved / Rejected) together with the rejection reason and review date
- **Persistent Cart**: the cart is stored in the database per user and restored automatically after sign-in from any device, with instant synchronization of the cart counter, and it is cleared once the order is completed or on sign-out
- **Modern UI**: a unified design system with an Arabic RTL interface — an elegant light storefront, a dark admin panel with a sidebar, and a vendor panel with the same dark look, soft cards and corners, light shadows and subtle animations, fully responsive on mobile

## Documentation
- [Project Planning](docs/Project-Planning/Project-Planning-and-Management.md)
- [Requirements & Stakeholder Analysis](docs/Requirements/Requirements-Gathering.md)
- [System Analysis & Design](docs/System-Analysis-Design/README.md)
  - [Architecture](docs/System-Analysis-Design/01-Problem-Statement-and-Architecture.md)
  - [Use Cases](docs/System-Analysis-Design/02-Use-Cases.md)
  - [Database Design](docs/System-Analysis-Design/03-Database-Design.md)
  - [Behavior Diagrams](docs/System-Analysis-Design/04-Behavior-Diagrams.md)
  - [UI/UX Design](docs/System-Analysis-Design/05-UI-UX-Design.md)
- [Combined Documentation (PDF)](docs/TechXpress-Documentation.pdf)
- [Presentation (PDF)](docs/TechXpress-Presentation.pdf)
- [Demo Script](docs/Presentation/Demo-Script.md)

## Key Features
- **Admin Payout History**: status filter tabs with counters, summary cards, a full DataTables table, and an audit trail that records who approved or rejected a request, when, and why, with the reserved amount released automatically on rejection
- **Google Sign-in**: fast sign-up/sign-in; the account is created as a customer and linked automatically if the email is already registered. The feature is **safely disabled** when Google keys are not configured
- **Role-based interfaces**: on sign-in, the admin is routed to the dashboard and the vendor to their store panel, and the storefront (products/cart/wishlist/search) is hidden from both because they work from their own panels
- **Wishlist**: save products, move them to the cart, and remove them, with a stock availability indicator
- **Retry Payment**: if a payment fails or the session is cancelled, the order stays in the "Pending Payment" state with a **"Pay Now"** button in the order history, on the order details page, and on the payment cancellation page. On retry, the system resumes **the same Stripe session** if it is still open (instead of creating a new one); if the session has already been completed and paid, the order is confirmed automatically and the user is moved to the success page — so the same order can never be paid twice. **The cart remains unchanged** when a payment fails or is cancelled and is only cleared after a successful payment, with a **dedicated page for handling payment errors** when Stripe cannot be reached (including retry and return-to-cart options)
- **Confirmed Total Sales**: the admin panel shows a "Confirmed Total Sales" card, and the vendor panel shows the vendor's total sales; both count only paid, shipped and delivered orders and exclude unpaid or cancelled orders
- **Platform Commission**: a fixed percentage (10% by default) of each order's value is calculated for the platform, recorded per order line, shown as a separate card in the admin panel, and reversed automatically when an order is cancelled or returned
- **Admin Analytics**: a standalone analytics page in the sidebar with a year filter that recalculates total sales, commission and expenses, a list of best-selling products with each product's contribution percentage, and **the governorates with the highest and lowest purchase volumes** based on the governorate stored with the order (with shipping-address parsing as a fallback for older orders), plus the net profit formula and margin
- **Governorate in Registration and Checkout**: a drop-down with the 28 Egyptian governorates when creating an account and at checkout (with autofill from the profile); the governorate is stored explicitly with the order to analyze purchasing regions accurately
- **Operating Expenses**: a standalone page for managing expenses from the sidebar, showing the total, the average and the largest category, with a complete deletable log, an expense breakdown by category, and its direct impact on net profit
- **Wallet and Top-Up**: the customer can top up their wallet at any time through Stripe Checkout with an amount from **$1.00 to $1,000.00**, and the balance is added as soon as the payment is confirmed (with duplicate crediting for the same payment session prevented). When a paid order is cancelled or a delivered order is returned, its full value (cash paid plus wallet balance used) is refunded to the wallet, and the balance can be used in any subsequent purchase from the checkout page, with a complete transaction log and a standalone "My Wallet" page
- **Product Reviews**: a star rating (1–5) plus a comment, restricted to **verified buyers only** (customers who completed a purchase of the product), one review per product per customer, with the average rating displayed
- **Admin User Management**: view all users with their roles, activate/suspend accounts, prevent suspending the last active admin or the current account, and block sign-in for suspended accounts
- **Seller Order Fulfillment**: view the orders that contain the vendor's products, grouped by order, with shipping data and per-vendor totals. **The vendor is responsible for shipping their own products**: start processing, confirm shipment with the shipping company name and tracking number (optional), then confirm delivery. Shipment status is updated per line item, and the overall order status advances automatically to "Shipped" / "Delivered" once all vendors are done, with the tracking number visible to the customer and the admin
- **Admin Product Oversight**: activate/deactivate any product
- **About Page**: an introduction to the platform, its vision, mission and shopping benefits
- **Contact Page**: a contact form with full input validation stored in the database, with an admin inbox (mark as read/delete) and an unread message counter
- **Password Reset**: a complete "Forgot password" flow plus a reset page with a secure token (ASP.NET Identity), with error messages localized into Arabic. **Note**: there is no email provider within the project scope, so in the development environment the reset link is displayed directly on screen, and in production the link is written to the log along with a generic message for the user
- **Custom 404 Page**: any non-existent URL shows a designed error page while preserving the 404 status code
- **Real Product Images**: the images are local under `wwwroot/images/products` and bound to the seed data so the display works on any device without internet access

## Tech Stack (Allowed Only)
- ASP.NET Core MVC
- Entity Framework Core 8
- ASP.NET Identity
- Stripe.net (Checkout Session, test mode) - used directly via HttpClient because of issues with the SDK types
- jQuery + DataTables + Toastr JS
- Bootstrap + custom CSS
- xUnit + Moq + in-memory SQLite (for data and service tests)
- Microsoft Azure (for deployment)

**Not allowed**: SignalR, Redis, Chart.js, SweetAlert, Twilio/SendGrid, Blob Storage, AutoMapper, MediatR, or any other libraries.

## Solution Structure
| Project | Purpose |
|---------|---------|
| TechXpress.Data | Data entities, database context, repositories, Unit of Work |
| TechXpress.Services | Business layer (Services), DTO models, service interfaces |
| TechXpress.Web | ASP.NET Core MVC application (user interfaces, controllers) |
| TechXpress.Data.Tests | Integration tests for repositories using in-memory SQLite |
| TechXpress.Services.Tests | Unit tests for services using Moq and xUnit |

## Architectural Structure
Controller → Service → IUnitOfWork → Repository → DbContext

- DbContext and IUnitOfWork are not used directly in controllers
- ASP.NET types are not used in the service layer
- Asynchronous data access with `AsNoTracking()` for read operations
- Multi-step write operations use transactions with try/catch, `ILogger<T>`, and `throw;`
- POST actions carry `[ValidateAntiForgeryToken]`
- Protected actions carry `[Authorize]` with the correct roles
- The user ID is taken from `User.FindFirstValue(ClaimTypes.NameIdentifier)`, not from the model or the URL
- Entities are not passed to views (views use DTOs)
- XML comments on public service interfaces

## Configuration

### appsettings.json
Contains the placeholders for these settings (non-sensitive values only — no secrets belong here):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TechXpressDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Platform": {
    "CommissionRate": 0.10
  },
  "Promotions": [
    { "Code": "SAVE10", "Percent": 10 },
    { "Code": "SAVE20", "Percent": 20 }
  ],
  "Stripe": {
    "SecretKey": "",
    "PublishableKey": ""
  },
  "Authentication": {
    "Google": {
      "ClientId": "",
      "ClientSecret": ""
    }
  },
  "AppSettings": {
    "BaseUrl": "https://localhost:7167",
    "AdminEmail": "admin@techxpress.com"
  }
}
```

> Security note: `AppSettings:AdminPassword` is **intentionally absent** from `appsettings.json`. The application creates the admin account only if the password is set in User Secrets (locally) or Azure App Settings (when deployed). If it is not set, the site runs normally without creating an admin account.

### User Secrets (for secret keys - never committed to the source repository)
Secrets must be configured in User Secrets for the Web project:

```bash
cd TechXpress.Web

# Connection string (locally: SQL Server Express or LocalDB)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=TechXpressDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"

# Stripe keys (test mode)
dotnet user-secrets set "Stripe:SecretKey" "sk_test_YOUR_SECRET_KEY"
dotnet user-secrets set "Stripe:PublishableKey" "pk_test_YOUR_PUBLISHABLE_KEY"

# Admin account password (created once on the first run)
dotnet user-secrets set "AppSettings:AdminPassword" "Admin@123"

# (Optional) Google sign-in
dotnet user-secrets set "Authentication:Google:ClientId" "YOUR_CLIENT_ID.apps.googleusercontent.com"
dotnet user-secrets set "Authentication:Google:ClientSecret" "YOUR_CLIENT_SECRET"
```

UserSecretsId for the Web project: `c1c2ed3b-cab2-4c00-9e7c-482267e62afc`

### Google Sign-in
1. In the [Google Cloud Console](https://console.cloud.google.com/apis/credentials), create an **OAuth 2.0 Client ID** of type *Web application*.
2. Add the authorized redirect URIs:
   - Locally (HTTPS — default profile): `https://localhost:7167/signin-google`
   - Locally (optional if you run the http-only profile): `http://localhost:5163/signin-google`
   - When deployed: `https://your-app.azurewebsites.net/signin-google`
3. Set `Authentication:Google:ClientId` and `Authentication:Google:ClientSecret` in User Secrets.
4. The "Continue with Google" button always appears on the sign-in and sign-up pages; if the keys are not configured, it appears disabled with a clear notice, and the rest of the site is unaffected.

Account behavior: a new user is created with the **Customer** role, and if the email is already registered, the Google account is linked to the existing account and signed in. The customer can later apply to join as a vendor from the "Become a Vendor" page.

> **Suspended accounts:** any account suspended by the admin (`IsActive = false`) cannot sign in either with email/password or via Google, and any active session is terminated automatically within two minutes (thanks to `SecurityStamp` updates and periodic validation).

### Required Settings in Azure App Service
When deploying to Microsoft Azure App Service, add the following application settings in the Azure Portal (Configuration → Application settings):

| Key | Value | Notes |
|--------|-------|---------|
| `ConnectionStrings__DefaultConnection` | Azure SQL database connection string | Full connection string |
| `Stripe__SecretKey` | Secret key from the Stripe Dashboard | Test or production mode |
| `Stripe__PublishableKey` | Publishable key from the Stripe Dashboard | Test or production mode |
| `AppSettings__AdminPassword` | Strong password | **Required** to create the admin account on a new database |
| `Authentication__Google__ClientId` | From the Google Cloud Console | Optional (to enable the Google button) |
| `Authentication__Google__ClientSecret` | From the Google Cloud Console | Optional (to enable the Google button) |
| `Platform__CommissionRate` | `0.10` | Platform commission rate (e.g. 10%) |
| `AppSettings__BaseUrl` | `https://your-app.azurewebsites.net` | Live site URL |
| `ASPNETCORE_ENVIRONMENT` | `Production` | To enable the generic error page + HSTS + Forwarded Headers |

### Note on Persistence in App_Data
Vendor documents are stored outside `wwwroot` under `App_Data/vendor-docs` for security reasons (they are not reachable through a direct URL).

When deploying to Azure App Service, note that the App Service file system is **not persistent** across restarts unless "Persistent File Share" is enabled or Azure Blob Storage is used. Since Blob Storage is not allowed in this project, the following is recommended:
1. Enable Azure App Service **Persistent File Share** for the `App_Data` path
2. Or back up the contents of `App_Data/vendor-docs` periodically

## Default Accounts (for the Development Environment)

| Role | Email | Password |
|-------|----------------|-------------|
| Admin | admin@techxpress.com | From the `AppSettings:AdminPassword` setting (User Secrets / Azure) |
| Vendor | vendor@techxpress.com | Vendor@123 (auto-approved via DbInitializer) |

> On the first run the application creates the roles automatically, and creates the admin account only if `AppSettings:AdminPassword` is set. The demo vendor is created by `DbInitializer` along with its products.

## Running the Project Locally

### Prerequisites
- .NET 8 SDK
- SQL Server (Express / LocalDB locally) or Azure SQL (for deployment)

### Run Steps
```bash
# Restore packages
dotnet restore TechXpress.slnx

# Configure secrets in User Secrets
cd TechXpress.Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=TechXpressDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
dotnet user-secrets set "AppSettings:AdminPassword" "Admin@123"
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..."
dotnet user-secrets set "Stripe:PublishableKey" "pk_test_..."

# Build the solution and run the tests
dotnet build ../TechXpress.slnx
dotnet test  ../TechXpress.slnx

# Run the application (creates the database and applies migrations automatically on startup)
dotnet run
```

Default development URL: `http://localhost:5163` (and HTTPS: `https://localhost:7167`).

## Running the Tests
```bash
dotnet test TechXpress.slnx
```

The test suite contains **177 tests** in total: **17** in `TechXpress.Data.Tests` and **160** in `TechXpress.Services.Tests`.

The tests cover:
- **CartService**: add a product, update quantity, remove, discount offers, empty cart
- **CartPersistenceService**: save the cart to the database, restore, clear, ignore anonymous users, and reject a cart larger than the limit
- **ProductService**: fetch products with filtering and paging, create, update, deactivate
- **OrderService**: create an order, change status (allowed transitions), cancel the order and restore stock
- **WalletService**: commission processing, commission reversal, payout request, approving/rejecting a payout request, recording audit data (who approved/rejected and when), releasing the reserved amount on rejection, and payout request counters
- **VendorService**: vendor application, accept, reject, open documents, and vendor dashboard statistics (products, orders and sales while excluding unpaid and cancelled orders from the total)
- **WishlistService**: add, duplicate prevention, availability, remove, ownership check
- **ContactService**: save a contact message, validate required fields, trim long values to column limits, order newest first, unread counter, mark as read, delete
- **ReviewService**: verified purchase, duplicate prevention, rating validity, average calculation
- **UserManagementService**: list users with roles, activation, prevent suspending the current account and the last active admin
- **VendorDocumentStorage**: save a document, open, delete, validate extension and size
- **VendorRepository**: get a vendor by user, by status, and all vendors
- **WalletRepository**: get transactions by vendor, pending payout requests, deposit verification

## Design System

- **Unified design system** in `wwwroot/css/site.css`: CSS variables (colors, spacing, radii, shadows), pill buttons, forms, product and category cards, chips, alerts, tables, pagination, and subtle entrance animations.
- **Storefront**: light background `#f4f6fb` with white surfaces, navy ink `#0b1220` and a gold accent `#f5b301`, a dark hero banner with light gradients and product images, an overlapping stats bar, category cards, a features section, and a vendor call-to-action banner.
- **Admin panel**: dark theme (`body.theme-dark`) with a fixed sidebar and active navigation state, a glass top bar, and a mobile dropdown menu.
- **Vendor panel**: uses the same dark admin-style shell and unified sidebar as the admin panel, with consistent navigation and status badges across all vendor pages.
- **Account pages**: a split design (dark identity panel + white form card) for the sign-in, sign-up and password reset pages.
- **Full RTL** with system fonts (Segoe UI / Cairo / Noto Kufi Arabic) and no external fonts or libraries.
- **Accessibility**: WCAG AA contrast, clear focus states, an `aria-label` on every icon button, and respect for `prefers-reduced-motion`.

## Quality & Accessibility

- The main pages were audited with **Lighthouse** (accessibility, best practices, SEO) and scored **100/100/100** for: home, products, product details, cart, checkout, profile, wishlist, about, contact, privacy policy, sign-in, sign-up, admin dashboard, and vendor dashboard.
- Correct hierarchical HTML heading order (`h1 → h2 → h3`) across all pages, using Bootstrap classes (`h5`/`h6`) to preserve the visual size without breaking the semantic structure.
- Color contrast compliant with **WCAG AA** for text and buttons on light surfaces (white cards and light sections).
- A `meta description` for every page (with custom descriptions for products), and a `wwwroot/robots.txt` file that blocks indexing of private areas (admin, account, cart, orders, vendor).
- Error pages: a custom **404** page in Arabic, and a generic error page in the production environment that does not expose technical details.

## Azure Deployment Checklist

- [ ] Create an App Service on Azure
- [ ] Create an Azure SQL database and connection string
- [ ] Add the application settings in the Azure Portal (table above) — including `AppSettings__AdminPassword`
- [ ] Set `ASPNETCORE_ENVIRONMENT=Production` (to enable HSTS + the generic error page + Forwarded Headers)
- [ ] (Optional) Configure the Google keys and add `https://your-app.azurewebsites.net/signin-google` to the Authorized redirect URIs
- [ ] Enable Persistent File Share for `App_Data` if needed
- [ ] Deploy the code via GitHub Actions, Azure CLI, or Visual Studio
- [ ] Apply migrations automatically on startup (`DbInitializer` calls `Database.MigrateAsync()` and creates the roles and the admin account)
- [ ] Verify that Stripe Checkout works in test mode (card `4242 4242 4242 4242`, any future date, any CVC)
- [ ] Test "Retry Payment": create an order, cancel the payment on the Stripe page, then click "Pay Now" from the order history
- [ ] Enable **HTTPS only** on the App Service (TLS/SSL settings → HTTPS Only) — the site then runs behind it with HSTS, a generic error page and Forwarded Headers
- [ ] Set `AppSettings__BaseUrl` to the actual site URL `https://...` (used as a fallback for Stripe return URLs)
- [ ] **Known limitation**: there is no Stripe Webhook in this project (it cannot be tested locally without a public URL). Payment confirmation happens through the success page and is then verified by retrieving the session from Stripe. Therefore, if the customer closes the browser **before** returning to the success page, the order remains "Pending Payment" even though the amount was charged; as soon as the customer clicks "Pay Now", the system recognizes that the session is complete and paid and confirms the order without a new charge. For real production, adding a `checkout.session.completed` webhook is recommended.
- [ ] Make sure the document links work (App_Data/vendor-docs)

## License
This project is part of the Digital Egypt Pioneers Initiative (DEPI) - Full Stack .NET Track.

> **Note on demo product images**: the images in `wwwroot/images/products` are taken from **Wikimedia Commons** and are used here for educational/demo purposes only. When the project is deployed commercially, they should be replaced with the store's actual product images.
