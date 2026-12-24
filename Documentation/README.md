# IsoTech – Mobile Shop Management System

A complete, role-based **Mobile Shop Management System** and electronics e-commerce storefront built with **ASP.NET Core MVC (.NET 9.0), C#, Microsoft SQL Server, Entity Framework Core 9.0, Bootstrap 5.3, and JavaScript**.

---

## Project Structure

```text
New IsoTech project/
├── IsoTech.sln
├── IsoTech.Web/
│   ├── Controllers/          # Home, Shop, Auth, Admin, Inventory, Billing
│   ├── Data/                 # ApplicationDbContext & DbInitializer
│   ├── Helpers/              # SessionExtensions (Cart & Wishlist keys)
│   ├── Migrations/           # EF Core InitialCreate (20261216201108_InitialCreate)
│   ├── Models/               # 13 Entity models + ViewModels
│   ├── Services/             # InventoryService, BillingService, ReportService
│   ├── Views/                # Razor Views for Public, Auth, Admin, Inventory, Billing
│   ├── wwwroot/              # isotech.css, isotech.js, verified product/category images
│   ├── appsettings.json      # SQL Server LocalDB connection string
│   └── Program.cs            # DI, Auth, Session, EF Core Migration & Seeding
├── Database/
│   └── IsoTech_SQLServer_Setup.sql
└── Documentation/
    ├── IsoTech_Complete_Project_Documentation.md
    ├── README.md
    ├── SQL_Server_Backup_And_Restore_Guide.md
    ├── User_Manual.md
    └── Demo_Sequence_And_Screenshots_Checklist.md
```

---

## Prerequisites

1. **Windows 10 / 11**
2. **.NET 9.0 SDK** (`dotnet --version` >= `9.0`)
3. **Microsoft SQL Server Express LocalDB** (`(localdb)\mssqllocaldb`) or SQL Server
4. **Visual Studio 2022 / 2026** (optional; `.NET CLI` works directly)

---

## Installation & Execution Instructions

### Option A: Using Visual Studio
1. Open `IsoTech.sln` in Visual Studio.
2. Verify the connection string in `IsoTech.Web/appsettings.json`:
   ```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=IsoTechMobileShopDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```
3. Set `IsoTech.Web` as the Startup Project and press **F5** (or **Ctrl+F5**).
4. On first startup, `Program.cs` automatically runs `DbInitializer.InitializeAsync()` to apply EF Core migrations and seed initial roles, staff accounts, categories, suppliers, 20 products, customers, GST settings, and a sample invoice.

### Option B: Using .NET CLI
1. Open a terminal in the solution root folder (`New IsoTech project`).
2. Restore and build:
   ```powershell
   dotnet restore IsoTech.sln
   dotnet build IsoTech.sln
   ```
3. (Optional) Apply EF Core migrations manually:
   ```powershell
   dotnet ef database update --project IsoTech.Web
   ```
4. Run the web application:
   ```powershell
   dotnet run --project IsoTech.Web
   ```
5. Open the URL shown in the terminal (e.g. `https://localhost:5001` or `http://localhost:5099`).

---

## Default Staff Login Credentials

Access the Staff Portal from the account icon in the header or `/Auth/Login`:

| Role | Username | Email | Password | Dashboard Route |
|---|---|---|---|---|
| **Admin** | `admin` | `admin@isotech.in` | `<configured-via-user-secrets>` | `/Admin` |
| **Inventory Manager** | `inventory` | `inventory@isotech.in` | `<configured-via-user-secrets>` | `/Inventory` |
| **Billing Staff** | `billing` | `billing@isotech.in` | `<configured-via-user-secrets>` | `/Billing` |

---

## Implemented Features Summary
- **Public Storefront:** Continuous single-page homepage, Shop filtering, Search, Quick View modal, Product Details, Session Cart, Wishlist, and Order Tracking (`INV-ISO-20261216-0001`).
- **Admin Module:** KPI Dashboard, Product CRUD, Employee CRUD & Role Assignment, Category Management, Configurable GST Settings (`CGST`, `SGST`, `IGST`), and Printable Sales/GST Reports.
- **Inventory Manager Module:** Stock Valuation Dashboard, Low/Out-of-Stock Alerts, Stock In / Stock Out / Exact Adjustment, Configurable `MinimumStockLevel`, and Stock Transaction History.
- **Billing Staff Module:** POS Counter, Customer CRUD & Purchase History, Intra-State & Inter-State GST Calculation, Unique Invoice Generation, Atomic Stock Deduction, and Print/PDF Tax Invoice.
