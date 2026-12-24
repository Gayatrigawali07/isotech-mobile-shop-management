# IsoTech – Mobile Shop Management System
## 15-Slide PowerPoint Presentation Outline

---

### Slide 1: Title Slide
- **Title:** IsoTech – Mobile Shop Management System
- **Subtitle:** Web-Based Retail Store & E-Commerce Platform (.NET Technology)
- **Tech Stack:** ASP.NET Core MVC (.NET 9.0) | C# | SQL Server | Entity Framework Core | Bootstrap 5
- **Presenter Details:** Student Name | Roll No. | Guide Name | Academic Year 2026

### Slide 2: Introduction
- **IsoTech** is a full-stack web application designed to digitize mobile and electronics retail operations.
- Manages smartphones (iPhones, Android), smartwatches, audio devices, chargers, power banks, and cases.
- Unifies a public e-commerce storefront with a secure, role-based internal management portal.

### Slide 3: Problem Statement
- Manual paper stock registers cause inventory mismatches and delayed restocking.
- Handwritten bills slow down customer checkout and introduce arithmetic/GST errors.
- Difficult to retrieve historical invoices for customer warranty or return inquiries.
- No separation of duties between store admin, stock managers, and billing cashiers.

### Slide 4: Project Objectives
- Digitize daily mobile shop operations in one centralized SQL Server database.
- Provide real-time stock tracking with configurable low-stock alerts.
- Enable fast POS billing with configurable CGST, SGST, and IGST calculations.
- Maintain customer records and complete purchase histories.
- Generate Daily, Weekly, Monthly, Yearly, and Product-Wise sales reports.

### Slide 5: Existing System vs. Proposed System
| Aspect | Existing Manual System | IsoTech Proposed System |
|---|---|---|
| Inventory | Paper ledgers | Real-time EF Core + SQL Server |
| Low Stock | Manual counting | Automated threshold alerts |
| Billing & GST | Manual calculation | Automated CGST/SGST/IGST & PDF invoice |
| Access Control | None | Cookie Auth + Role-Based Authorization |
| Storefront | None | Responsive e-commerce homepage |

### Slide 6: Technology Stack
- **Frontend:** HTML5, CSS3, Bootstrap 5.3, Bootstrap Icons, JavaScript (AJAX Cart, Wishlist, Quick View)
- **Backend:** ASP.NET Core MVC (.NET 9.0), C#
- **Database & ORM:** Microsoft SQL Server / LocalDB (`IsoTechMobileShopDb`), Entity Framework Core 9.0
- **Security:** Cookie Authentication (`IsoTech.Auth`), BCrypt Password Hashing, Anti-Forgery CSRF Tokens

### Slide 7: System Architecture (Three-Tier MVC)
- **Presentation Tier:** Razor Views (`Views/`), `isotech.css`, `isotech.js`, MVC Controllers
- **Business Logic Tier:** `InventoryService`, `BillingService`, `ReportService`
- **Data Access Tier:** `ApplicationDbContext` (EF Core Code First) & SQL Server

### Slide 8: System Flowchart
- **Flow:** Start &rarr; Home Page &rarr; Login &rarr; Authentication Check (Retry if invalid) &rarr; Role-Based Routing (`Admin`, `InventoryManager`, `BillingStaff`) &rarr; SQL Server + EF Core &rarr; Sales Report Generation &rarr; End.
- *(Insert Figure 3.1 from `IsoTech_Project_Report.pdf`)*

### Slide 9: Database Design
- **13 Application Tables + 12 Foreign Keys** (`20261216201108_InitialCreate`):
  - Auth & Staff: `Roles`, `Users`, `Employees`
  - Catalog & Stock: `Categories`, `Suppliers`, `Products`, `StockTransactions`
  - Sales & Billing: `Customers`, `GSTSettings`, `Sales`, `SaleDetails`, `Invoices`
  - Storefront: `WishlistItems`
- *(Insert Figure 3.6 ER Diagram)*

### Slide 10: Admin Module
- KPI Dashboard (Products, Employees, Customers, Sales, Today's & Total Revenue).
- Full Product CRUD with image upload and homepage section tagging.
- Employee CRUD with role assignment and active/inactive status toggle.
- Configurable GST Settings and Printable Sales & GST Reports.

### Slide 11: Inventory Manager Module
- Inventory Valuation Dashboard (Total Units, Available, Low Stock, Out of Stock, Stock Value).
- Real-time Low-Stock & Out-of-Stock Alerts based on configurable `MinimumStockLevel`.
- Stock In, Stock Out (with availability validation), and Exact Adjustment.
- Full `StockTransactions` audit history.

### Slide 12: Billing Staff Module
- Interactive POS Counter with product search and out-of-stock protection.
- Customer CRUD, Quick-Add modal, and Purchase History view.
- Automatic Intra-State (`CGST + SGST`) and Inter-State (`IGST`) calculation.
- Atomic SQL transaction: deducts stock, generates unique `INV-ISO-...` invoice, and supports Print / PDF export.

### Slide 13: Testing Results
- **Build Verification:** 0 Warnings, 0 Errors (`IsoTech.Web.dll`).
- **E2E QA Suite:** **15 / 15 Test Cases Passed (`QA-01` – `QA-15`)**:
  - Database & Migrations, Role Restrictions, Product/Employee CRUD, Stock In/Out, Low-Stock Alerts, CGST/SGST/IGST Math, Stock Deduction, Storefront AJAX, Order Tracking, and Browser Console/Responsive UI (`0` errors).

### Slide 14: Future Enhancements
*(Planned architectural extensions, not implemented in current release)*
1. **Barcode Scanner Support:** USB/Bluetooth barcode scanning on POS and Stock In screens.
2. **Online Payment Integration:** UPI / Razorpay gateway for self-service online checkout.
3. **Mobile App Integration:** REST API endpoints for Android/iOS store companion apps.

### Slide 15: Conclusion & Thank You
- **IsoTech** delivers a complete, secure, and database-driven Mobile Shop Management System.
- Unifies public e-commerce browsing with real-time inventory, GST billing, and sales analytics.
- **Thank You! Questions & Live Demo.**
