# IsoTech – Mobile Shop Management System
## Complete Academic Project Report

---

**Project Title:** IsoTech – Mobile Shop Management System  
**Project Brand Name:** IsoTech  
**Domain:** Web Application Development (.NET Technology)  
**Technology Stack:** ASP.NET Core MVC (.NET 9.0), C#, Microsoft SQL Server, Entity Framework Core 9.0, HTML5, CSS3, Bootstrap 5, JavaScript  

---

## Certificate

> **BONAFIDE CERTIFICATE**
>
> This is to certify that the project report entitled **"IsoTech – Mobile Shop Management System"** is a bonafide work carried out and submitted in partial fulfillment of the academic requirements for **Web Application Development (.NET Technology)**.
>
> - **Project Brand:** IsoTech  
> - **Submitted By:** _______________________  
> - **Roll / Seat No.:** _______________________  
> - **Project Guide:** _______________________  
> - **Head of Department:** _______________________  
> - **Date:** _______________________  

---

## Declaration

I hereby declare that the project work entitled **"IsoTech – Mobile Shop Management System"** is an original work developed using ASP.NET Core MVC, C#, Microsoft SQL Server, and Entity Framework Core. The implemented features, database schema, and test results documented in this report accurately reflect the working software system.

---

## Acknowledgement

I express my sincere gratitude to my project guide, faculty members, and department for their valuable guidance, technical review, and encouragement throughout the design, development, and end-to-end QA verification of **IsoTech – Mobile Shop Management System**.

---

## Abstract

**IsoTech** is a full-stack web-based **Mobile Shop Management System** developed using **ASP.NET Core MVC (.NET 9.0), C#, Microsoft SQL Server, Entity Framework Core 9.0, HTML5, CSS3, Bootstrap 5.3, and JavaScript**. The system digitizes retail mobile store operations by unifying a responsive public electronics e-commerce storefront with a secure, role-based internal retail management portal.

The application implements a **Three-Tier MVC Architecture** with **Cookie-Based Authentication**, **BCrypt password hashing**, and **Role-Based Authorization** across three staff roles: **Admin**, **Inventory Manager**, and **Billing Staff**. It manages smartphones (Apple iPhones and Android phones), smartwatches, wireless audio/headphones, chargers, power banks, and protective cases across **13 SQL Server application tables** (`Roles`, `Users`, `Employees`, `Categories`, `Suppliers`, `Products`, `StockTransactions`, `Customers`, `GSTSettings`, `Sales`, `SaleDetails`, `Invoices`, and `WishlistItems`). Atomic SQL Server transactions ensure accurate stock deduction during Point-of-Sale (POS) billing, configurable CGST/SGST/IGST tax calculations, unique invoice generation, and printable sales reports. All 15 end-to-end QA test cases passed with zero build warnings or errors.

---

## Table of Contents

1. Chapter 1: Introduction  
2. Chapter 2: System Analysis & Feasibility Study  
3. Chapter 3: System Design (Architecture, Flowcharts, DFD, Use Case, Activity, ER & Database Design)  
4. Chapter 4: Technology Stack  
5. Chapter 5: Module Description  
6. Chapter 6: Implementation  
7. Chapter 7: Testing & Verified QA Results  
8. Chapter 8: Advantages & Limitations  
9. Chapter 9: Future Enhancements  
10. Chapter 10: Conclusion  
11. Bibliography  

---

## Chapter 1: Introduction

### 1.1 Project Overview
**IsoTech** is a centralized retail management and e-commerce web application tailored for mobile and electronics shops. It bridges customer-facing product discovery with back-office inventory control, staff management, POS billing, and GST reporting.

### 1.2 Purpose & Objectives
1. Digitize day-to-day mobile shop operations.
2. Manage inventory efficiently with real-time Stock In, Stock Out, Stock Adjustment, and configurable low-stock alerts.
3. Generate GST-compliant bills and unique invoices quickly with print/PDF support.
4. Maintain centralized customer records and purchase histories.
5. Improve sales tracking via Daily, Weekly, Monthly, Yearly, and Product-Wise reports.
6. Reduce manual errors and eliminate paper-based stock/billing registers.

### 1.3 Scope
The system covers:
- **Public Storefront:** Continuous single-page homepage, product search, category/brand/deal filtering, product details, quick-view modal, wishlist, shopping cart, and invoice-based order tracking.
- **Staff Portal:** Role-isolated dashboards for **Admin**, **Inventory Manager**, and **Billing Staff**.

### 1.4 Problem Statement
Manual stock ledgers and handwritten billing in mobile shops cause stock mismatches, slow customer checkout, inability to detect low-stock items in time, difficulty retrieving past customer invoices for warranty claims, and error-prone GST calculations.

### 1.5 Existing System vs. Proposed System (IsoTech)
| Feature | Existing Manual System | Proposed IsoTech System |
|---|---|---|
| Stock Management | Paper registers; prone to human error | Real-time EF Core + SQL Server tracking with audit trail |
| Low-Stock Detection | Manual physical counting | Automated dashboard alerts based on `MinimumStockLevel` |
| Billing & GST | Manual calculator & paper bills | Automated CGST/SGST or IGST calculation & print-ready Tax Invoice |
| Access Control | Shared physical counter | Cookie Authentication + Role-Based Authorization (`Admin`, `InventoryManager`, `BillingStaff`) |
| Online Presence | None | Complete responsive e-commerce storefront |

---

## Chapter 2: System Analysis & Feasibility Study

### 2.1 Functional Requirements
- **FR-01:** Public continuous homepage displaying Hero banner, Top Brands, Limited Time Offers countdown, Collections, Promotional Banners, Best Sellers, Featured Smartphones, Smartwatches & Audio, Accessories & Chargers, and Footer.
- **FR-02:** Product search, category/brand/discount filtering, Quick View modal, Product Details, Cart, Wishlist, and Order Tracking by Invoice Number.
- **FR-03:** Secure staff login using username or email with BCrypt password verification and role-based dashboard routing.
- **FR-04:** Admin CRUD for Products, Categories, Employees (with role assignment and activation status), configurable GST settings, and Sales/GST Reports.
- **FR-05:** Inventory Manager Stock In, Stock Out, Exact Adjustment, configurable `MinimumStockLevel`, low/out-of-stock alerts, and transaction history.
- **FR-06:** Billing Staff POS counter with product search, cart, customer CRUD, customer purchase history, discount support, CGST/SGST or IGST calculation, unique invoice generation, and atomic stock deduction.

### 2.2 Non-Functional Requirements
- **Security:** Anti-forgery CSRF tokens (`[ValidateAntiForgeryToken]`), parameterized EF Core queries (SQL injection protection), BCrypt password hashing, HTTP-only session cookies, and `[Authorize(Roles = "...")]` enforcement.
- **Data Integrity:** `BeginTransactionAsync()` wraps billing and stock adjustments so partial updates cannot occur.
- **Usability & Responsiveness:** Bootstrap 5 responsive layout verified at desktop (`1280x800`) and mobile (`375x812`) viewports with zero horizontal overflow.

### 2.3 Feasibility Study
- **Technical Feasibility:** Built on .NET 9.0, ASP.NET Core MVC, EF Core 9.0, and SQL Server LocalDB—standard, well-supported enterprise technologies.
- **Economic Feasibility:** Uses free/open-source .NET SDK, Bootstrap 5, and SQL Server Express/LocalDB with zero licensing overhead.
- **Operational Feasibility:** Role-specific dashboards keep workflows simple and intuitive for store staff.

### 2.4 Hardware & Software Requirements
- **Hardware:** 64-bit Dual-Core CPU, 8 GB RAM, 5 GB available storage.
- **Software:** Windows 10/11, .NET 9.0 SDK, Visual Studio 2022/2026, Microsoft SQL Server / LocalDB (`(localdb)\mssqllocaldb`).

---

## Chapter 3: System Design

### 3.1 System Architecture (MVC + Three-Tier Architecture)
1. **Presentation Tier:** Razor Views (`Views/`), Bootstrap 5.3, `isotech.css`, `isotech.js`, and MVC Controllers (`HomeController`, `ShopController`, `AuthController`, `AdminController`, `InventoryController`, `BillingController`).
2. **Business Logic Tier:** Service layer (`InventoryService`, `BillingService`, `ReportService`) encapsulating stock validation, GST math, duplicate invoice prevention, and reporting aggregation.
3. **Data Access Tier:** `ApplicationDbContext` (EF Core 9 Code First) with `InitialCreate` migration (`20261216201108_InitialCreate`) and `DbInitializer` communicating with Microsoft SQL Server.

### 3.2 Complete System Flowchart
```mermaid
flowchart TD
    A[START] --> B[HOME PAGE]
    B --> C[LOGIN]
    C --> D{Authentication Check}
    D -- NO --> E[Retry Login]
    E --> C
    D -- YES --> F[ROLE-BASED ACCESS]
    F --> G[ADMIN: Dashboard, Products, Employees, GST, Reports]
    F --> H[INVENTORY MANAGER: Dashboard, Stock In/Out, Low Stock Alerts, History]
    F --> I[BILLING STAFF: POS Cart, Customers, GST Calculation, Tax Invoice]
    G --> J[(DATABASE LAYER: SQL SERVER + EF CORE)]
    H --> J
    I --> J
    J --> K[SALES REPORT GENERATION & TRACKING]
    K --> L[END]
```

### 3.3 Data Flow Diagram (DFD Level 0)
```mermaid
flowchart LR
    Cust[Customer / Public User] -->|Browse, Search, Cart, Track Order| Sys((IsoTech Mobile Shop System))
    Admin[Admin] -->|Product, Employee, GST & Report Requests| Sys
    Inv[Inventory Manager] -->|Stock In/Out & Alert Thresholds| Sys
    Bill[Billing Staff] -->|Customer Info & POS Bill| Sys
    Sys -->|Product Catalog, Cart, Invoice Status| Cust
    Sys -->|KPIs, Sales & GST Reports| Admin
    Sys -->|Stock Levels & Low-Stock Alerts| Inv
    Sys -->|Printable GST Tax Invoice| Bill
```

### 3.4 Data Flow Diagram (DFD Level 1)
```mermaid
flowchart TD
    U[Staff / Customer] -->|1.0 Login / Browse| P1[1.0 Auth & Storefront]
    P1 -->|Verify User| D1[(Users & Roles)]
    P1 -->|Fetch Catalog| D2[(Products & Categories)]
    U -->|2.0 Manage Stock| P2[2.0 Inventory Management]
    P2 -->|Update Qty & Log| D2
    P2 -->|Insert Audit| D3[(StockTransactions)]
    U -->|3.0 Create Bill| P3[3.0 POS Billing & GST]
    P3 -->|Read GST| D4[(GSTSettings)]
    P3 -->|Deduct Stock| D2
    P3 -->|Save Sale & Invoice| D5[(Sales, SaleDetails, Invoices)]
    U -->|4.0 Generate Reports| P4[4.0 Sales Reporting]
    D5 --> P4
```

### 3.4b Data Flow Diagram (DFD Level 2 – POS Billing & Inventory Sub-Processes)
```mermaid
flowchart TD
    Cashier[Customer / Billing Staff] -->|Select Product & Qty| P31[3.1 Validate Stock]
    P31 -->|Read AvailableQuantity| D2[(Products)]
    P31 -->|Valid Items| P32[3.2 Compute Discount & Taxable Value]
    P32 -->|Taxable Amount| P33[3.3 Calculate GST: CGST+SGST or IGST]
    D4[(GSTSettings)] -->|Rates 9%/9%/18%| P33
    P33 -->|GrandTotal| P34[3.4 Deduct Stock, Log Ledger & Issue Invoice]
    P34 -->|Update Qty| D2
    P34 -->|Insert Sale Audit| D3[(StockTransactions)]
    P34 -->|Insert Sale, Details & Invoice| D5[(Sales & Invoices)]
```

### 3.5 Use Case Diagram
```mermaid
flowchart LR
    Admin((Admin)) --> UC1[Manage Products & Categories]
    Admin --> UC2[Manage Employees & Roles]
    Admin --> UC3[Configure GST Rates]
    Admin --> UC4[View Daily/Weekly/Monthly/Yearly Reports]
    Inv((Inventory Manager)) --> UC5[Stock In / Stock Out / Adjustment]
    Inv --> UC6[View Low-Stock & Out-of-Stock Alerts]
    Inv --> UC7[View Stock History]
    Bill((Billing Staff)) --> UC8[Manage Customers & View History]
    Bill --> UC9[POS Billing & Generate Tax Invoice]
    Bill --> UC10[Print / Save Invoice as PDF]
    Cust((Customer)) --> UC11[Browse, Search, Quick View, Cart, Wishlist, Track Order]
```

### 3.6 Activity Diagram (POS Billing & Stock Deduction)
```mermaid
flowchart TD
    S([Start]) --> A[Billing Staff Opens POS]
    A --> B[Search & Add Products to POS Cart]
    B --> C[Select or Quick-Add Customer]
    C --> D[Enter Discount, Payment Method & Inter-State Flag]
    D --> E[Click Generate GST Invoice]
    E --> F{Stock Available?}
    F -- No --> G[Rollback & Show Error] --> B
    F -- Yes --> H[Deduct Product Stock & Log StockTransaction]
    H --> I[Calculate CGST+SGST or IGST]
    I --> J[Generate Unique InvoiceNumber & Commit SQL Transaction]
    J --> K[Display Printable Tax Invoice]
    K --> E2([End])
```

### 3.7 Entity-Relationship (ER) Diagram
```mermaid
erDiagram
    Roles ||--o{ Users : assigns
    Users ||--o| Employees : maps_to
    Categories ||--o{ Products : categorizes
    Suppliers ||--o{ Products : supplies
    Products ||--o{ StockTransactions : tracks
    Products ||--o{ SaleDetails : sold_in
    Customers ||--o{ Sales : places
    Users ||--o{ Sales : bills
    Sales ||--o{ SaleDetails : contains
    Sales ||--|| Invoices : generates
    Products ||--o{ WishlistItems : saved_in
    GSTSettings {
        int GSTSettingId PK
        string SettingName
        decimal CGSTRate
        decimal SGSTRate
        decimal IGSTRate
        bool IsActive
    }
```

### 3.8 Class Diagram (Core Domain, Services & Controllers)
```mermaid
classDiagram
    class Product {
        +int ProductId
        +string Name
        +string Brand
        +string SKU
        +decimal SellingPrice
        +int AvailableQuantity
        +int DiscountPercentage
    }
    class Sale {
        +int SaleId
        +string SaleNumber
        +decimal Subtotal
        +decimal TotalGSTAmount
        +decimal GrandTotal
    }
    class Invoice {
        +int InvoiceId
        +string InvoiceNumber
        +string Status
    }
    class ContactMessage {
        +int ContactMessageId
        +string FullName
        +string Email
        +string Message
    }
    class IBillingService {
        <<interface>>
        +GetActiveGSTSettingAsync()
        +CreateSaleAndInvoiceAsync()
    }
    class IInventoryService {
        <<interface>>
        +AdjustStockAsync()
    }
    class IReportService {
        <<interface>>
        +GetSalesReportAsync()
    }
    class ApplicationDbContext {
        +DbSet~Product~ Products
        +DbSet~Sale~ Sales
        +DbSet~Invoice~ Invoices
        +DbSet~ContactMessage~ ContactMessages
    }
    Sale "1" *-- "many" SaleDetail : contains
    Sale "1" -- "1" Invoice : generates
    IBillingService ..> ApplicationDbContext : uses
    IInventoryService ..> ApplicationDbContext : uses
    IReportService ..> ApplicationDbContext : uses
```

### 3.9 Sequence Diagram (Checkout / POS Billing Transaction)
```mermaid
sequenceDiagram
    actor User as Customer / Billing Staff
    participant Ctrl as ShopController / BillingController
    participant Svc as BillingService
    participant DB as ApplicationDbContext (SQL Server)

    User->>Ctrl: Submit Checkout / GenerateInvoice
    Ctrl->>Svc: CreateSaleAndInvoiceAsync(customerId, items, discount, isInterState, paymentMethod)
    Svc->>DB: BeginTransactionAsync()
    loop For each cart item
        Svc->>DB: Query Product & check AvailableQuantity
        Svc->>DB: Deduct AvailableQuantity & Add StockTransaction
    end
    Svc->>DB: Read active GSTSettings (CGST/SGST/IGST)
    Svc->>DB: Insert Sale, SaleDetails & Invoice (INV-ISO-...)
    Svc->>DB: SaveChangesAsync() & CommitAsync()
    Svc-->>Ctrl: (Success=true, Invoice)
    Ctrl-->>User: Redirect to Printable Tax Invoice
```

### 3.8 Database Design (13 Application Tables + 12 Foreign Keys)
1. **Roles** (`RoleId` PK, `RoleName` Unique, `Description`)
2. **Users** (`UserId` PK, `Username` Unique, `Email` Unique, `PasswordHash`, `FullName`, `IsActive`, `CreatedAt`, `RoleId` FK)
3. **Employees** (`EmployeeId` PK, `UserId` FK, `EmployeeCode` Unique, `FullName`, `Email`, `Phone`, `Designation`, `Salary`, `JoiningDate`, `Address`, `IsActive`)
4. **Categories** (`CategoryId` PK, `Name`, `Slug` Unique, `Description`, `ImageUrl`, `DisplayOrder`, `IsActive`)
5. **Suppliers** (`SupplierId` PK, `CompanyName`, `ContactPerson`, `Phone`, `Email`, `Address`, `GSTNumber`, `IsActive`)
6. **Products** (`ProductId` PK, `Name`, `Brand`, `Model`, `SKU` Unique, `ShortDescription`, `Description`, `CategoryId` FK, `SupplierId` FK, `PurchasePrice`, `OriginalPrice`, `SellingPrice`, `AvailableQuantity`, `MinimumStockLevel`, `ImageUrl`, `SectionTag`, `IsFeatured`, `IsActive`, `CreatedAt`)
7. **StockTransactions** (`StockTransactionId` PK, `ProductId` FK, `TransactionType`, `Quantity`, `PreviousStock`, `NewStock`, `UnitCost`, `ReferenceNote`, `PerformedByUserId` FK, `TransactionDate`)
8. **Customers** (`CustomerId` PK, `FullName`, `Phone`, `Email`, `Address`, `City`, `State`, `GSTIN`, `CreatedAt`)
9. **GSTSettings** (`GSTSettingId` PK, `SettingName`, `CGSTRate`, `SGSTRate`, `IGSTRate`, `IsActive`, `UpdatedAt`)
10. **Sales** (`SaleId` PK, `SaleNumber` Unique, `CustomerId` FK, `BilledByUserId` FK, `SaleDate`, `Subtotal`, `DiscountAmount`, `CGSTAmount`, `SGSTAmount`, `IGSTAmount`, `TotalGSTAmount`, `GrandTotal`, `PaymentMethod`, `PaymentStatus`, `IsInterState`, `Notes`)
11. **SaleDetails** (`SaleDetailId` PK, `SaleId` FK, `ProductId` FK, `Quantity`, `UnitPrice`, `LineTotal`)
12. **Invoices** (`InvoiceId` PK, `InvoiceNumber` Unique, `SaleId` FK, `IssuedDate`, `DueDate`, `Status`, `CustomerName`, `CustomerPhone`, `BillingAddress`, `Notes`)
13. **WishlistItems** (`WishlistItemId` PK, `SessionKey`, `UserId`, `ProductId` FK, `CreatedAt`)

---

## Chapter 4: Technology Stack
- **Frontend:** HTML5, CSS3 (`wwwroot/css/isotech.css`), Bootstrap 5.3.3, Bootstrap Icons 1.11.3, JavaScript (`wwwroot/js/isotech.js`).
- **Backend:** ASP.NET Core MVC (.NET 9.0), C#.
- **Database & ORM:** Microsoft SQL Server / LocalDB (`IsoTechMobileShopDb`), Entity Framework Core 9.0.0 (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`).
- **Security:** Cookie Authentication (`IsoTech.Auth`), `BCrypt.Net-Next` (`4.0.3`), Anti-Forgery CSRF Tokens.

---

## Chapter 5: Module Description
1. **Public Storefront (`HomeController`, `ShopController`):** Single-page continuous homepage with 20 seeded products across 4 curated sections, category/brand/deal filtering, Quick View modal, Product Details, Session Cart, SQL-backed Wishlist, and Invoice Order Tracking.
2. **Authentication Module (`AuthController`):** Login via username or email, BCrypt verification, role-based routing (`Admin` → `/Admin`, `InventoryManager` → `/Inventory`, `BillingStaff` → `/Billing`), Logout, and Access Denied page.
3. **Admin Module (`AdminController`):** Store KPI dashboard, Product CRUD (with image upload), Employee CRUD (with role assignment & status toggle), Category management, Configurable GST settings, and Sales/GST Reports.
4. **Inventory Manager Module (`InventoryController`):** Stock valuation dashboard, Low-Stock & Out-of-Stock alerts, Stock In / Stock Out / Exact Adjustment, configurable `MinimumStockLevel`, and Stock History audit log.
5. **Billing Staff Module (`BillingController`):** POS billing counter, Customer CRUD & purchase history, Intra-State (CGST+SGST) & Inter-State (IGST) calculation, unique invoice generation, and printable Tax Invoice view.

---

## Chapter 6: Implementation
- **Database Layer:** `Data/ApplicationDbContext.cs` configures all 13 tables, unique indexes (`SKU`, `Username`, `Email`, `RoleName`, `Slug`, `SaleNumber`, `InvoiceNumber`), and decimal precision. `Data/DbInitializer.cs` seeds roles, default staff users, 8 categories, 2 suppliers, 20 products with verified real photographs, 3 customers, active GST settings (`9% CGST`, `9% SGST`, `18% IGST`), and 1 initial invoice (`INV-ISO-20261216-0001`).
- **Transactional Billing (`Services/BillingService.cs`):** Uses `BeginTransactionAsync()` to validate stock, deduct `AvailableQuantity`, log `StockTransaction`, compute GST from active `GSTSettings`, generate a collision-free `INV-ISO-YYYYMMDD-XXXXXX` number, and commit atomically.

---

## Chapter 7: Testing & Verified QA Results

### 7.1 Testing Methodology
The system was verified through **Build Verification**, **SQL Server Schema & Migration Inspection**, **End-to-End Automated HTTP/Cookie/CSRF Integration Testing**, and **Live Browser UI & Console Testing** across desktop (`1280x800`) and mobile (`375x812`) viewports.

### 7.2 Actual Executed QA Test Cases (15 / 15 Passed)

| Test Case ID | Feature | Expected Result | Actual Result | Status | Error Details | Fix Applied |
|---|---|---|---|---|---|---|
| **QA-01** | SQL Server connection & EF Core migration | `IsoTechMobileShopDb` created via `InitialCreate` and tracked in `__EFMigrationsHistory` | Initially hit missing `__EFMigrationsHistory` and `PendingModelChangesWarning` with `dotnet-ef` 8.0.11; after fix, `20261216201108_InitialCreate` applied cleanly. | **PASS** | `Invalid object name '__EFMigrationsHistory'` & `PendingModelChangesWarning` | Updated `dotnet-ef` to `9.0.0`, removed duplicate migration, dropped DB, and ran `dotnet ef database update`. |
| **QA-02** | Database tables & relationships | All 13 app tables + 12 FKs + seeded rows present | Verified 14 tables (`__EFMigrationsHistory` + 13 app tables), 12 FKs, and all seeded counts. | **PASS** | None | None |
| **QA-03** | Admin login, dashboard & product CRUD | `admin` logs in, `/Admin` loads KPIs, Create/List/Delete product works | Logged in as `admin`, `/Admin` loaded `IsoTech Admin Dashboard`, created & verified `QA-TEST-7589`, then deleted it. | **PASS** | None | None |
| **QA-04** | Employee management & role assignment | Admin can create employee with role & delete test record | Created `qaemp147@isotech.in`, verified in `/Admin/Employees`, cleaned up via `/Admin/DeleteEmployee`. | **PASS** | None | None |
| **QA-05** | Inventory Manager login & stock operations | `inventory` logs in, StockIn/StockOut updates quantity & logs history | `/Inventory` loaded; `StockIn (+2)` and `StockOut (-2)` on `ProductId=1` verified (`17 -> 17`) and logged `QA StockIn`. | **PASS** | None | None |
| **QA-06** | Low-stock & out-of-stock alerts | Products at/below `MinimumStockLevel` appear in alerts | `/Inventory` displayed `Low & Out of Stock Alerts` with `Sony WH-1000XM5 Wireless ANC Headphones` (stock `3 <= 5`). | **PASS** | None | None |
| **QA-07** | Billing Staff login & POS billing | `billing` logs in, `/Billing` loads POS catalog & cart | Logged in as `billing`, `/Billing` loaded POS product table, customer selector, and GST rates. | **PASS** | None | None |
| **QA-08** | Customer management & purchase history | `/Billing/Customers` and `/Billing/CustomerHistory/1` return 200 | Both returned HTTP `200`. | **PASS** | None | None |
| **QA-09** | CGST, SGST & IGST calculations | Intra-state applies 9%+9% CGST/SGST; Inter-state applies 18% IGST | On `₹2,499.00`: Intra-state `CGST=224.91`, `SGST=224.91`, `IGST=0.00`, `GrandTotal=2948.82`; Inter-state `IGST=449.82`, `GrandTotal=2948.82`. | **PASS** | None | None |
| **QA-10** | Invoice generation & printing | Unique invoice generated & `/Billing/Invoice/{id}` renders Tax Invoice | Both intra-state and inter-state invoices rendered `Tax Invoice` with itemized table, GST breakdown, and print button. | **PASS** | None | None |
| **QA-11** | Stock deduction after billing | Billing 1 unit of `ProductId=8` deducts stock by 1 | Stock deducted `38 -> 37` atomically during billing (restored to `38` after QA). | **PASS** | None | None |
| **QA-12** | Homepage, Shop, Search, Details, Cart & Wishlist | Storefront pages return 200, all 32 images load, AJAX cart/wishlist/QuickView work | `/` returned `200` with `32/32` images loaded (`0` broken). `/Shop?q=iPhone`, `/Shop/Details/1`, `/Shop/QuickViewJson?id=1`, `/Shop/AddToCart`, `/Shop/Cart`, `/Shop/ToggleWishlist`, `/Shop/Wishlist` all passed. | **PASS** | None | None |
| **QA-13** | Order tracking | Valid invoice displays order; invalid shows not-found | `INV-ISO-20261216-0001` displayed details; `INV-FAKE-999` displayed `"No invoice found"`. | **PASS** | None | None |
| **QA-14** | Authentication, authorization & role restrictions | Unauthenticated `/Admin` redirects to Login; cross-role access shows Access Denied | Unauthenticated `/Admin` → Login; `billing` → `/Admin` & `/Inventory` → `Access Denied`; `inventory` → `/Billing` → `Access Denied`. | **PASS** | None | None |
| **QA-15** | Responsive UI & browser console errors | Zero JS console errors, zero 404s, no horizontal overflow on mobile (`375x812`) | Browser QA observed **0 console errors**, **0 failed requests** (29/29 assets HTTP `200`), and **0 horizontal overflow** at `375x812`. | **PASS** | Minor modal overlap between `div.row.g-4` and `.btn-close` in `#quickViewModal`. | Updated modal header/body padding in `Views/Shared/_Layout.cshtml` and rebuilt cleanly (0 warnings, 0 errors). |

---

## Chapter 8: Advantages & Limitations
- **Advantages:** Centralized SQL Server data, atomic stock/billing transactions, configurable GST rates, clean role separation, responsive e-commerce storefront, and printable tax invoices.
- **Limitations:** Requires a Microsoft SQL Server / LocalDB instance; online customer payment checkout is scoped as a future enhancement (customers finalize GST invoices at the store billing counter).

---

## Chapter 9: Future Enhancements
*(The following features are architectural future enhancements and are **not** implemented in the current release)*:
1. **Barcode Scanner Support:** Direct USB/Bluetooth barcode scanning into POS product search and stock-in forms.
2. **Online Payment Integration:** Payment gateway integration (UPI / Razorpay / Cards) for self-service online checkout.
3. **Mobile App Integration:** RESTful API endpoints for an Android/iOS companion app for store managers and customers.

---

## Chapter 10: Conclusion
**IsoTech – Mobile Shop Management System** successfully delivers a unified, secure, and database-driven retail mobile shop solution using ASP.NET Core MVC (.NET 9.0), C#, Microsoft SQL Server, and Entity Framework Core. All 15 end-to-end QA test cases passed, confirming full readiness for academic submission and live demonstration.

---

## Bibliography
1. Microsoft Learn – *ASP.NET Core MVC Overview* (https://learn.microsoft.com/aspnet/core/mvc/overview)
2. Microsoft Learn – *Entity Framework Core Documentation* (https://learn.microsoft.com/ef/core/)
3. Bootstrap 5.3 Documentation (https://getbootstrap.com/docs/5.3/)
4. Wikimedia Commons – *Verified Product Photography* (https://commons.wikimedia.org/)
