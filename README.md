# IsoTech — Mobile Shop Management System

**IsoTech** is a full-stack **ASP.NET Core 9.0 MVC** e-commerce storefront and retail store management platform built for mobile and electronics shops. It unifies an online customer shopping experience with a role-based internal operations portal for **Admin**, **Inventory Manager**, and **Billing Staff**, backed by **SQL Server** and **Entity Framework Core 9.0**.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Key Features](#key-features)
- [Technologies Used](#technologies-used)
- [System Architecture](#system-architecture)
- [Project Folder Structure](#project-folder-structure)
- [End-to-End Project Workflow](#end-to-end-project-workflow)
- [Database Overview](#database-overview)
- [Screenshots](#screenshots)
- [Prerequisites](#prerequisites)
- [Installation & Setup](#installation--setup)
- [How to Run](#how-to-run)
- [Additional Documentation](#additional-documentation)

---

## Project Overview

Traditional mobile retail shops often rely on disconnected tools for online product browsing, stock tracking, and in-store GST billing. **IsoTech** solves this by combining both sides of the business into one unified web application sharing a single SQL Server database:

- **Online Customer Storefront:** Customers can browse smartphones, laptops, smartwatches, audio gear, and accessories, filter by brand or price, manage wishlists and carts, place orders, track orders, and submit support inquiries.
- **Role-Based Staff Portal:** Authenticated staff members are routed automatically by role (`Admin`, `InventoryManager`, `BillingStaff`) to dedicated dashboards for catalog management, stock adjustments, point-of-sale (POS) GST invoicing, and sales reporting.

---

## Key Features

### 1. Customer Storefront (`HomeController`, `ShopController`)
- **Homepage Showcase:** Hero banner, shopping benefits bar, category collections, promotional banners, Best Sellers, Featured Smartphones, Smartwatches & Audio, Mobile Accessories & Chargers, Top Brands, and Limited Time Offers sidebar.
- **Product Discovery:** Full-text search, category browsing, brand and price-range filtering, Quick View modal, and dedicated product detail pages.
- **Cart, Wishlist & Checkout:** Session/database-backed shopping cart with quantity updates, wishlist toggling, Buy Now flow, checkout with customer & shipping details, and invoice generation.
- **Order Tracking & Support:** Live order status lookup (`/Shop/TrackOrder`), About page, Help page, and database-persisted Contact Us support form.

### 2. Authentication & Role-Based Access Control (`AuthController`)
- Cookie-based authentication (`CookieAuthenticationDefaults.AuthenticationScheme`) with **BCrypt.Net-Next** password hashing.
- Role-based authorization (`[Authorize(Roles = "...")]`) protecting `/Admin`, `/Inventory`, and `/Billing` routes with automatic role-based post-login redirection and a dedicated Access Denied page (`/Auth/AccessDenied`).
- Customer registration and login alongside staff portal authentication.

### 3. Admin Module (`AdminController`, `ReportService`)
- **Analytics Dashboard:** Live KPIs for revenue, orders, stock alerts, and sales trends.
- **Product & Category Management:** Full CRUD operations for products and categories (`Create`, `Edit`, `Delete`, stock levels, discounts, images).
- **Employee Management:** Manage staff accounts and role assignments.
- **GST Settings & Sales Reports:** Configurable GST rates and date-filtered sales reports with **CSV export**.

### 4. Inventory Management Module (`InventoryController`, `InventoryService`)
- **Inventory Dashboard:** Real-time stock overview and low-stock alert indicators.
- **Stock Operations:** Perform **Stock In**, **Stock Out**, and **Stock Adjustments** with reason tracking.
- **Audit Trail:** Complete `StockTransaction` history log for every inventory change.

### 5. Billing / POS Module (`BillingController`, `BillingService`)
- **Point-of-Sale Terminal:** Fast product search, cart assembly, customer selection/creation, and payment method selection.
- **Automated GST Calculation:** Computes CGST/SGST/total tax based on configured `GstSettings`.
- **Tax Invoice Generation:** Generates printable A4 tax invoices and maintains customer billing history.

---

## Technologies Used

| Layer | Technology / Package | Purpose |
| :--- | :--- | :--- |
| **Backend Framework** | ASP.NET Core 9.0 MVC (`net9.0`), C# | MVC controllers, Razor views, DI container, routing, middleware |
| **ORM & Migrations** | Entity Framework Core 9.0 (`Microsoft.EntityFrameworkCore.SqlServer`, `Tools`) | Code-first entity mapping, LINQ queries, migrations |
| **Database** | Microsoft SQL Server / SQL Server LocalDB | Relational storage for catalog, auth, inventory, orders, invoices |
| **Security & Auth** | `BCrypt.Net-Next` (4.0.3), ASP.NET Core Cookie Auth, Anti-Forgery Tokens, .NET User Secrets | Password hashing, session cookies, CSRF protection, secret management |
| **Service Layer** | `BillingService`, `InventoryService`, `ReportService` | Encapsulated business logic for POS billing, stock control, and reports |
| **Frontend** | Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap 5, jQuery, JavaScript | Responsive storefront & staff portal UI |

---

## System Architecture

IsoTech follows a **layered ASP.NET Core MVC architecture**:

1. **Presentation Layer (`Views/` & `wwwroot/`):** Razor `.cshtml` views styled with Bootstrap 5 and custom CSS (`isotech.css`), enhanced with client-side JavaScript.
2. **Controller Layer (`Controllers/`):** `HomeController`, `ShopController`, `AuthController`, `AdminController`, `InventoryController`, and `BillingController` handle HTTP requests, model validation, authorization attributes, and responses.
3. **Service Layer (`Services/`):** `BillingService`, `InventoryService`, and `ReportService` isolate transactional business logic (GST calculation, stock updates, CSV reporting).
4. **Data Access Layer (`Data/` & `Models/`):** `ApplicationDbContext` (EF Core `DbContext`) maps domain entities across 14 SQL Server tables, initialized and seeded by `DbInitializer`.

Architecture and ER diagrams are available in [`Documentation/Architecture_Diagrams/`](Documentation/Architecture_Diagrams/):
- [01_System_Architecture.svg](Documentation/Architecture_Diagrams/01_System_Architecture.svg)
- [02_MVC_Architecture.svg](Documentation/Architecture_Diagrams/02_MVC_Architecture.svg)
- [03_Auth_And_RBAC.svg](Documentation/Architecture_Diagrams/03_Auth_And_RBAC.svg)
- [07_Database_ER_Diagram.svg](Documentation/Architecture_Diagrams/07_Database_ER_Diagram.svg)

---

## Project Folder Structure

```text
IsoTech.sln
├── IsoTech.Web/                        # ASP.NET Core 9.0 MVC Web Application
│   ├── Controllers/
│   │   ├── HomeController.cs           # Homepage, About, Contact, Help
│   │   ├── ShopController.cs           # Catalog, Search, Details, Cart, Wishlist, Checkout, TrackOrder
│   │   ├── AuthController.cs           # Login, Register, Logout, AccessDenied
│   │   ├── AdminController.cs          # Dashboard, Products, Categories, Employees, GST, Reports
│   │   ├── InventoryController.cs      # Inventory Dashboard, Stock In/Out/Adjust, History
│   │   └── BillingController.cs        # POS Billing, Customers, Invoices, History
│   ├── Data/
│   │   ├── ApplicationDbContext.cs     # EF Core DbContext & table configurations
│   │   └── DbInitializer.cs            # Migration runner & initial data/role seeder
│   ├── Migrations/                     # EF Core database migrations
│   ├── Models/
│   │   ├── AuthAndStaffModels.cs       # User, Role, Employee entities
│   │   ├── CatalogAndInventoryModels.cs# Category, Product, StockTransaction, WishlistItem
│   │   ├── SalesAndBillingModels.cs    # Customer, Order, OrderItem, Invoice, GstSetting, ContactMessage
│   │   ├── ViewModels.cs               # Strongly typed page & form ViewModels
│   │   └── ErrorViewModel.cs
│   ├── Services/
│   │   ├── BillingService.cs           # POS billing & GST invoice generation
│   │   ├── InventoryService.cs         # Stock mutations & low-stock checks
│   │   └── ReportService.cs            # Sales analytics & CSV export
│   ├── Views/                          # Razor views grouped by controller + Shared layouts
│   ├── wwwroot/                        # Static CSS, JS, product images, logos, Bootstrap
│   ├── appsettings.json                # Connection string & logging configuration
│   └── Program.cs                      # DI registration, Auth middleware, routing
├── Database/
│   └── IsoTech_SQLServer_Setup.sql     # Standalone SQL Server setup script
└── Documentation/
    ├── Architecture_Diagrams/          # 11 SVG architecture, RBAC, ER & navigation diagrams
    ├── Screenshots/                    # Desktop (raw/annotated) & mobile screenshots
    ├── User_Manual.md
    ├── IsoTech_Complete_Project_Documentation.md
    └── Viva_Questions_And_Answers.md
```

---

## End-to-End Project Workflow

### Storefront Shopping Workflow
```text
Home Page (/) ─▶ Browse / Search (/Shop) ─▶ Product Details (/Shop/Details/{id})
      │                                              │
      ▼                                              ▼
Track Order (/Shop/TrackOrder) ◀─ Checkout (/Shop/Checkout) ◀─ Cart (/Shop/Cart)
```

### Staff Portal & Role-Based Workflow
```text
Login Page (/Auth/Login) ─▶ POST Credentials ─▶ BCrypt Verification & Role Lookup
      │
      ├── Role: Admin            ─▶ /Admin/Dashboard      (Products, Categories, Employees, GST, Reports)
      ├── Role: InventoryManager ─▶ /Inventory/Dashboard  (Stock In/Out, Adjustments, Stock History)
      └── Role: BillingStaff     ─▶ /Billing/Pos          (POS Billing, Customer Lookup, GST Invoices)
```

---

## Database Overview

The application uses **SQL Server / LocalDB** (`IsoTechMobileShopDb`) managed via **Entity Framework Core** migrations and `DbInitializer`:
- **Auth & Staff:** `Users`, `Roles`, `Employees`
- **Catalog & Inventory:** `Categories`, `Products`, `StockTransactions`, `WishlistItems`
- **Sales, Billing & Support:** `Customers`, `Orders`, `OrderItems`, `Invoices`, `GstSettings`, `ContactMessages` (plus EF Core `__EFMigrationsHistory`)

---

## Screenshots

### Customer Storefront (Desktop & Mobile)
| Homepage | Shop Catalog | Product Details |
| :---: | :---: | :---: |
| ![Homepage](Documentation/Screenshots/raw/01_home.png) | ![Shop Catalog](Documentation/Screenshots/raw/03_shop.png) | ![Product Details](Documentation/Screenshots/raw/05_details.png) |

| Shopping Cart | Checkout | Mobile Storefront |
| :---: | :---: | :---: |
| ![Cart](Documentation/Screenshots/raw/06_cart.png) | ![Checkout](Documentation/Screenshots/raw/07_checkout.png) | ![Mobile Home](Documentation/Screenshots/mobile/m01_home_mobile.png) |

### Role-Based Staff Portal
| Staff Login | Admin Dashboard | Inventory Management | Billing POS & Invoice |
| :---: | :---: | :---: | :---: |
| ![Login](Documentation/Screenshots/raw/09_login.png) | ![Admin Dashboard](Documentation/Screenshots/raw/11_admin_dashboard.png) | ![Inventory](Documentation/Screenshots/raw/18_inventory_manage.png) | ![Billing POS](Documentation/Screenshots/raw/20_billing_pos.png) |

---

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- **SQL Server Express** or **SQL Server LocalDB** (included with Visual Studio 2022)
- **Visual Studio 2022** or **VS Code** (optional)

---

## Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Gayatrigawali07/isotech-mobile-shop-management.git
   cd isotech-mobile-shop-management
   ```

2. **Configure Seeded Staff Passwords (Required for fresh database initialization):**
   Seeded staff passwords are kept out of source control. Configure them locally using **.NET User Secrets** or environment variables before running against a fresh database:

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
   - Optionally, you can run `Database/IsoTech_SQLServer_Setup.sql` in SQL Server Management Studio (SSMS).

4. **Restore and Build in Release Mode:**
   ```bash
   dotnet restore IsoTech.sln
   dotnet build IsoTech.sln -c Release
   ```

---

## How to Run

1. **Run via .NET CLI:**
   ```bash
   dotnet run --project IsoTech.Web/IsoTech.Web.csproj
   ```
2. **Or Run via Visual Studio 2022:**
   - Open `IsoTech.sln`.
   - Set `IsoTech.Web` as the startup project and press **F5** (or **Ctrl+F5**).
3. **Open in Browser:**
   - Navigate to the local URL shown in the terminal output (for example, `http://localhost:5098` or `https://localhost:7xxx`).

---

## Additional Documentation

- [Complete Project Documentation](Documentation/IsoTech_Complete_Project_Documentation.md)
- [User Manual](Documentation/User_Manual.md)
- [Project Testing Report](Documentation/Project_Testing_Report/Project_Testing_Report.md)
- [SQL Server Backup & Restore Guide](Documentation/SQL_Server_Backup_And_Restore_Guide.md)
- [Viva Questions & Answers](Documentation/Viva_Questions_And_Answers.md)
