# IsoTech — Mobile Shop Management System

**IsoTech** is a full-stack **ASP.NET Core 9.0 MVC** e-commerce storefront and retail store management platform built for mobile and electronics shops. It unifies an online customer shopping experience with role-based internal operations for **Admin**, **Inventory Manager**, and **Billing Staff**, backed by **SQL Server** and **Entity Framework Core**.

---

## Features

### Customer Storefront
- Responsive homepage featuring curated collections, best sellers, featured smartphones, smartwatches & audio, accessories, and promotional banners.
- Product catalog with search, category browsing, brand/price filtering, quick view, and detailed product pages.
- Persistent shopping cart, wishlist, order tracking, contact support form, and checkout with invoice generation.

### Role-Based Staff Portal
- **Authentication & RBAC:** Cookie-based authentication with `BCrypt.Net-Next` password hashing and role-based access control (`Admin`, `InventoryManager`, `BillingStaff`).
- **Admin Module:** Sales analytics dashboard, product management, category management, employee management, GST configuration, and sales reports with CSV export.
- **Inventory Module:** Real-time stock tracking, Stock In / Stock Out / adjustment operations, transaction history, and low-stock alerts.
- **Billing / POS Module:** Point-of-sale product search, customer selection, payment method selection, automated GST calculation, and printable A4 tax invoices.

---

## Technologies Used

- **Backend:** ASP.NET Core 9.0 MVC (`net9.0`), C#
- **ORM & Database:** Entity Framework Core 9.0 (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`), SQL Server / LocalDB
- **Security:** `BCrypt.Net-Next` (4.0.3), ASP.NET Core Cookie Authentication, Anti-Forgery Tokens, .NET User Secrets
- **Frontend:** Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap 5, jQuery, JavaScript

---

## Project Structure

```text
IsoTech.sln
├── IsoTech.Web/                # ASP.NET Core 9.0 MVC application
│   ├── Controllers/            # Storefront, Auth, Admin, Inventory, Billing controllers
│   ├── Data/                   # ApplicationDbContext & DbInitializer
│   ├── Migrations/             # EF Core database migrations
│   ├── Models/                 # Domain entities and ViewModels
│   ├── Views/                  # Razor views & shared layouts
│   ├── wwwroot/                # Static assets (CSS, JS, images, libraries)
│   ├── appsettings.json        # Application configuration & LocalDB connection string
│   └── Program.cs              # Application entry point & middleware pipeline
├── Database/                   # SQL Server setup script (IsoTech_SQLServer_Setup.sql)
└── Documentation/              # Architecture diagrams, testing reports, guides & screenshots
```

---

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server Express or SQL Server LocalDB (included with Visual Studio 2022)
- Visual Studio 2022 or VS Code (optional)

---

## Setup & Database Configuration

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Gayatrigawali07/isotech-mobile-shop-management.git
   cd isotech-mobile-shop-management
   ```

2. **Configure Seeded Staff Passwords (Required for fresh database initialization):**
   Seeded staff passwords are not stored in source control. Configure them locally using **.NET User Secrets** or environment variables before running against a fresh database:

   Using **.NET User Secrets** (recommended for local development):
   ```bash
   dotnet user-secrets set "SeedUsers:AdminPassword" "<your-admin-password>" --project IsoTech.Web/IsoTech.Web.csproj
   dotnet user-secrets set "SeedUsers:InventoryPassword" "<your-inventory-password>" --project IsoTech.Web/IsoTech.Web.csproj
   dotnet user-secrets set "SeedUsers:BillingPassword" "<your-billing-password>" --project IsoTech.Web/IsoTech.Web.csproj
   ```

   Or using **Environment Variables**:
   - `SeedUsers__AdminPassword` (or `ISOTECH_ADMIN_PASSWORD`)
   - `SeedUsers__InventoryPassword` (or `ISOTECH_INVENTORY_PASSWORD`)
   - `SeedUsers__BillingPassword` (or `ISOTECH_BILLING_PASSWORD`)

3. **Database Setup:**
   - By default, `IsoTech.Web/appsettings.json` connects to SQL Server LocalDB (`IsoTechMobileShopDb`) via Windows Integrated Security (`Trusted_Connection=True`).
   - On first run, `DbInitializer` automatically applies EF Core migrations and seeds roles, categories, products, GST settings, and any configured staff accounts.
   - Optionally, execute `Database/IsoTech_SQLServer_Setup.sql` in SQL Server Management Studio (SSMS).

4. **Restore and build in Release mode:**
   ```bash
   dotnet restore IsoTech.sln
   dotnet build IsoTech.sln -c Release
   ```

---

## How to Run the Project

1. **Run using .NET CLI:**
   ```bash
   dotnet run --project IsoTech.Web/IsoTech.Web.csproj
   ```
2. **Or run in Visual Studio:**
   - Open `IsoTech.sln` in Visual Studio 2022.
   - Set `IsoTech.Web` as the startup project and press **F5** (or **Ctrl+F5**).
3. **Open in Browser:**
   - Navigate to the local URL printed in the terminal (e.g., `http://localhost:5098` or `https://localhost:7xxx`).
