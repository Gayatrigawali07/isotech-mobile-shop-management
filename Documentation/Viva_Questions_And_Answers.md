# IsoTech – Mobile Shop Management System
## 105+ Viva Questions and Answers (College Project Preparation)

---

### Section 1: Project Introduction, Objectives & Problem Statement

**Q1. What is the title and brand name of your project?**  
**A:** The project title is **Mobile Shop Management System** and the official brand name is **IsoTech**.

**Q2. What is the main purpose of IsoTech?**  
**A:** IsoTech digitizes the daily operations of a mobile and electronics shop—managing products, inventory, customer records, GST billing, invoice printing, and sales reporting—alongside a public e-commerce storefront.

**Q3. What types of products does IsoTech manage?**  
**A:** It manages Apple iPhones, Android smartphones (Samsung, OnePlus, Nothing), smartwatches, wireless headphones/earbuds, fast chargers, power banks, screen guards, and protective cases.

**Q4. What are the main objectives of your project?**  
**A:** To digitize shop operations, track inventory in real time, prevent selling out-of-stock items, generate GST-compliant bills quickly, maintain customer purchase histories, and provide Daily/Weekly/Monthly/Yearly sales reports.

**Q5. What problem does IsoTech solve?**  
**A:** Traditional mobile shops rely on paper registers and manual calculators, which cause stock mismatches, slow billing, missed low-stock alerts, lost customer warranty records, and GST calculation errors. IsoTech solves this with a centralized SQL Server database and automated workflows.

**Q6. What is the difference between the Existing System and your Proposed System?**  
**A:** The existing manual system uses paper registers, manual stock counting, and handwritten bills with no role security. IsoTech provides automated EF Core + SQL Server stock tracking, low-stock alerts, configurable GST billing, role-based dashboards, and an online storefront.

**Q7. Who are the target users of IsoTech?**  
**A:** Public shoppers (browsing, searching, cart, wishlist, order tracking) and three internal staff roles: **Admin**, **Inventory Manager**, and **Billing Staff**.

---

### Section 2: Technology Stack & Architecture

**Q8. Which technology stack did you use to build IsoTech?**  
**A:**
- **Frontend:** HTML5, CSS3, Bootstrap 5.3, Bootstrap Icons, JavaScript  
- **Backend:** ASP.NET Core MVC (.NET 9.0), C#  
- **Database:** Microsoft SQL Server / LocalDB (`IsoTechMobileShopDb`)  
- **ORM:** Entity Framework Core 9.0  
- **Security:** Cookie Authentication & BCrypt.Net-Next  

**Q9. What is ASP.NET Core MVC?**  
**A:** It is Microsoft's cross-platform, open-source web framework that follows the **Model-View-Controller (MVC)** design pattern to build dynamic, scalable, and testable web applications.

**Q10. Explain the MVC Architecture in your project.**  
**A:**
- **Model:** Represents data and business entities (e.g., `Product`, `Sale`, `Invoice`, `Customer`) in `Models/`.  
- **View:** Razor `.cshtml` files in `Views/` that render the HTML UI using Bootstrap 5.  
- **Controller:** Classes in `Controllers/` (e.g., `HomeController`, `AdminController`, `InventoryController`, `BillingController`) that handle user requests, call services, and return Views or JSON.

**Q11. How does your project implement Three-Tier Architecture?**  
**A:**
1. **Presentation Tier:** Razor Views, CSS/JS, and MVC Controllers.  
2. **Business Logic Tier:** Service classes (`InventoryService`, `BillingService`, `ReportService`) handling stock rules, GST calculations, and report aggregation.  
3. **Data Access Tier:** `ApplicationDbContext` (EF Core) communicating with SQL Server.

**Q12. Why did you use C# for the backend?**  
**A:** C# is strongly typed, object-oriented, fast, and integrates natively with ASP.NET Core MVC, LINQ, async/await programming, and Entity Framework Core.

**Q13. Why did you use Bootstrap 5 on the frontend?**  
**A:** Bootstrap 5 provides a responsive 12-column grid system, pre-built modals, cards, tables, forms, and utility classes so the website works cleanly on both desktop (`1280x800`) and mobile (`375x812`) screens.

**Q14. Where is JavaScript used in IsoTech?**  
**A:** In `wwwroot/js/isotech.js` for the Limited Time Offers live countdown timer, AJAX Add-to-Cart updates, AJAX Wishlist heart toggle, toast notifications, and loading the Quick View modal via `/Shop/QuickViewJson`.

**Q15. What is Razor syntax in `.cshtml` files?**  
**A:** Razor allows embedding server-side C# code (using `@`) directly inside HTML templates to render dynamic database data such as product lists, prices, and user roles.

**Q16. What is Dependency Injection (DI) and where is it used?**  
**A:** DI is a design pattern built into ASP.NET Core (`Program.cs`) where services like `ApplicationDbContext`, `IInventoryService`, `IBillingService`, and `IReportService` are registered with `AddScoped` and injected into controllers automatically.

**Q17. What is `Program.cs` in .NET 9?**  
**A:** `Program.cs` is the application entry point where services (EF Core, Authentication, Authorization, Session, Services) and middleware (`UseStaticFiles`, `UseRouting`, `UseSession`, `UseAuthentication`, `UseAuthorization`) are configured.

**Q18. Why does middleware order matter in `Program.cs`?**  
**A:** `UseSession()` and `UseAuthentication()` must run before `UseAuthorization()` and `MapControllerRoute()` so the user's session and identity claims are loaded before role checks execute.

---

### Section 3: SQL Server & Entity Framework Core

**Q19. What is Microsoft SQL Server / LocalDB?**  
**A:** SQL Server is Microsoft's relational database management system (RDBMS). LocalDB (`(localdb)\mssqllocaldb`) is a lightweight developer edition of SQL Server that runs locally with Visual Studio.

**Q20. What is Entity Framework Core (EF Core)?**  
**A:** EF Core is an Object-Relational Mapper (ORM) for .NET that lets developers work with SQL Server tables as C# classes (`DbSet<T>`) and LINQ queries instead of writing raw SQL for every operation.

**Q21. Which EF Core approach did you use—Code First or Database First?**  
**A:** **Code First.** We wrote C# model classes first, configured them in `ApplicationDbContext`, generated the `InitialCreate` migration (`20261216201108_InitialCreate`), and EF Core created the SQL Server tables.

**Q22. What is `ApplicationDbContext`?**  
**A:** It is our `DbContext` class in `Data/ApplicationDbContext.cs` that represents a session with SQL Server, exposes `DbSet<T>` properties for all 13 tables, and configures keys, indexes, and relationships in `OnModelCreating`.

**Q23. What is a Migration in EF Core?**  
**A:** A migration is a version-controlled C# snapshot of schema changes (`Migrations/20261216201108_InitialCreate.cs`) that EF Core applies to SQL Server and tracks in the `__EFMigrationsHistory` table.

**Q24. What is `DbInitializer.cs`?**  
**A:** It is our startup seeder class (`Data/DbInitializer.cs`) that automatically creates the 3 roles, 3 default staff users/employees, 8 categories, 2 suppliers, 20 products, 3 customers, default GST settings, and 1 sample invoice if the database is empty.

**Q25. How many tables are in your SQL Server database?**  
**A:** There are **13 application tables** (`Roles`, `Users`, `Employees`, `Categories`, `Suppliers`, `Products`, `StockTransactions`, `Customers`, `GSTSettings`, `Sales`, `SaleDetails`, `Invoices`, `WishlistItems`) plus `__EFMigrationsHistory` (14 tables total) and **12 foreign keys**.

**Q26. What is a Primary Key (PK)?**  
**A:** A column (or set of columns) that uniquely identifies every row in a table and cannot be `NULL` (e.g., `ProductId` in `Products`, `SaleId` in `Sales`).

**Q27. What is a Foreign Key (FK)?**  
**A:** A column in one table that references the Primary Key of another table to enforce referential integrity (e.g., `CategoryId` in `Products` references `Categories.CategoryId`).

**Q28. What is a Unique Index and where did you use it?**  
**A:** A unique index prevents duplicate values in a column. We applied unique indexes on `Products.SKU`, `Users.Username`, `Users.Email`, `Roles.RoleName`, `Employees.EmployeeCode`, `Categories.Slug`, `Sales.SaleNumber`, and `Invoices.InvoiceNumber`.

**Q29. What is an ER Diagram?**  
**A:** An Entity-Relationship Diagram visually shows database entities (tables), their attributes, and the cardinality of relationships (`1:1`, `1:N`) between them—for example, one `Sale` has many `SaleDetails` and one `Invoice`.

**Q30. What is a DFD (Data Flow Diagram)?**  
**A:** A DFD shows how data moves through the system. **DFD Level 0** shows the whole IsoTech system interacting with external actors (Customer, Admin, Inventory Manager, Billing Staff). **DFD Level 1** breaks it into sub-processes (Auth & Storefront, Inventory Management, POS Billing, Sales Reporting).

**Q31. What is the difference between `Sale` and `SaleDetail`?**  
**A:** `Sales` stores header-level bill data (customer, date, subtotal, discount, GST, grand total). `SaleDetails` stores each individual product line item, quantity, unit price, and line total belonging to that sale.

**Q32. Why is `DeleteBehavior.Restrict` used on `SaleDetails -> Product`?**  
**A:** To prevent accidentally deleting a product that has historical sales records, preserving past invoices and financial audit integrity.

**Q33. What happens if an Admin tries to delete a product that already has sales?**  
**A:** In `AdminController.DeleteProduct`, the system checks `SaleDetails`. If sales exist, it safely deactivates the product (`IsActive = false`) instead of deleting it.

**Q34. How does EF Core protect against SQL Injection?**  
**A:** EF Core uses parameterized SQL queries for all LINQ operations, so user input is never concatenated directly into SQL strings.

---

### Section 4: Authentication, Authorization & Security

**Q35. What is Authentication?**  
**A:** Authentication verifies *who* the user is—checking their username/email and password during login.

**Q36. What is Authorization?**  
**A:** Authorization verifies *what* an authenticated user is allowed to access—checking their role (`Admin`, `InventoryManager`, `BillingStaff`).

**Q37. How are passwords stored in IsoTech?**  
**A:** Passwords are never stored in plain text. They are hashed using **BCrypt** (`BCrypt.Net.BCrypt.HashPassword`) and verified with `BCrypt.Net.BCrypt.Verify`.

**Q38. How does Role-Based Routing work after login?**  
**A:** In `AuthController.Login`, after verifying credentials, `RedirectByRole` routes `Admin` to `/Admin`, `InventoryManager` to `/Inventory`, and `BillingStaff` to `/Billing`.

**Q39. What happens if a Billing Staff user tries to open `/Admin`?**  
**A:** Because `AdminController` has `[Authorize(Roles = "Admin")]`, ASP.NET Core blocks access and redirects the user to `/Auth/AccessDenied`.

**Q40. What happens if an unauthenticated user opens `/Inventory`?**  
**A:** They are automatically redirected to `/Auth/Login` with a `ReturnUrl` parameter.

**Q41. How is CSRF (Cross-Site Request Forgery) prevented?**  
**A:** Every state-changing POST form includes `@Html.AntiForgeryToken()`, and controller POST actions are decorated with `[ValidateAntiForgeryToken]`.

**Q42. How does Cookie Authentication work in IsoTech?**  
**A:** Upon successful login, `HttpContext.SignInAsync` issues an encrypted HTTP-only cookie (`IsoTech.Auth`) containing the user's ID, Name, Email, Username, and Role claims, valid for 8 hours.

---

### Section 5: Public Storefront & Homepage

**Q43. How is the IsoTech homepage structured?**  
**A:** It is a single continuous scrolling page containing: Top Announcement Bar, Sticky Navigation Bar, Hero Banner + Top Brands + Limited Time Offers Countdown, Shopping Benefits, Explore Our Latest Collections, Promotional Banners, Best Sellers This Week, Featured Smartphones, Smartwatches & Audio, Mobile Accessories & Chargers, and Footer.

**Q44. Are homepage products hardcoded or loaded from SQL Server?**  
**A:** All homepage categories and products are loaded dynamically from SQL Server via `HomeController.Index()` using `SectionTag` (`BestSeller`, `FeaturedSmartphone`, `SmartwatchAudio`, `AccessoryCharger`).

**Q45. How does the Product Search and Filtering work?**  
**A:** `ShopController.Index` filters active products in SQL Server by search keyword (`q` matching Name, Brand, Model, or ShortDescription), `category` slug, `brand`, `deals` flag, and `sort` order (`price_asc`, `price_desc`, `discount`).

**Q46. How does the Quick View modal work?**  
**A:** Clicking the eye icon triggers a JavaScript `fetch` call to `/Shop/QuickViewJson?id={id}`, which returns product JSON and populates the Bootstrap modal without reloading the page.

**Q47. How is the Shopping Cart stored on the public storefront?**  
**A:** It is stored in ASP.NET Core Session (`IsoTechCart`) using `SessionExtensions` (`SetObjectAsJson` / `GetObjectFromJson`), and updated dynamically via `/Shop/AddToCart`.

**Q48. How is the Wishlist stored?**  
**A:** Wishlist items are persisted in the SQL Server `WishlistItems` table linked to a session key (`WishlistSessionKey`) via `/Shop/ToggleWishlist`.

**Q49. How does the Order Tracking feature work?**  
**A:** On `/Home/TrackOrder`, a user enters an Invoice Number (e.g., `INV-ISO-20261216-0001`). `HomeController.TrackOrder` queries `Invoices` joined with `Sale` and `SaleDetails` and displays the order status and items.

**Q50. How are product discounts calculated on product cards?**  
**A:** The `Product` model has a computed `[NotMapped]` property `DiscountPercentage` that calculates `Math.Round(((OriginalPrice - SellingPrice) / OriginalPrice) * 100)`.

---

### Section 6: Admin Module

**Q51. What KPIs are shown on the Admin Dashboard?**  
**A:** Total Products, Total Employees, Total Customers, Total Sales count, Today's Sales Revenue, Total Revenue, Recent Transactions, and Low Stock Alerts.

**Q52. What operations can Admin perform on Products?**  
**A:** Full CRUD: View/Search products, Create product (with file upload or image URL), Edit product details, and Delete/Deactivate product.

**Q53. How does image upload work when creating a product?**  
**A:** `AdminController.CreateProduct` accepts an `IFormFile? imageFile`, saves it with a unique GUID filename inside `wwwroot/images/products/`, and stores the relative `/images/products/...` path in SQL Server.

**Q54. How does Employee Management work?**  
**A:** Admin can add an employee along with their login `Username`, `Password`, and `RoleId` (`Admin`, `InventoryManager`, `BillingStaff`), update their role/designation/salary, activate/deactivate them, or delete them.

**Q55. When an Admin deactivates an employee, can they still log in?**  
**A:** No. `UpdateEmployeeRoleAndStatus` sets `IsActive = false` on both `Employee` and `User`, and `AuthController.Login` only allows `u.IsActive == true`.

**Q56. Can GST rates be changed without editing code?**  
**A:** Yes. Admin can open `/Admin/GSTSettings` and update `CGSTRate`, `SGSTRate`, and `IGSTRate` in the `GSTSettings` table.

---

### Section 7: Inventory Manager Module

**Q57. What metrics are shown on the Inventory Dashboard?**  
**A:** Total Stock Units, Available Products count, Low Stock Alerts count, Out of Stock count, Total Stock Value (sum of `AvailableQuantity * PurchasePrice`), alert lists, and recent stock movements.

**Q58. What are the three stock adjustment types in `/Inventory/ManageStock`?**  
**A:** `StockIn` (adds quantity), `StockOut` (subtracts quantity after checking availability), and `Adjustment` (sets exact stock quantity).

**Q59. Can Inventory Manager deduct more stock than is available?**  
**A:** No. `InventoryService.AdjustStockAsync` validates `prevStock < quantity` and returns an error without modifying the database.

**Q60. How do Low-Stock Alerts work?**  
**A:** Each product has a configurable `MinimumStockLevel` (default `5`). Whenever `AvailableQuantity <= MinimumStockLevel`, it is flagged in yellow/red on the Admin and Inventory dashboards.

**Q61. What is stored in `StockTransactions`?**  
**A:** Every stock movement (`StockIn`, `StockOut`, `Sale`, `Adjustment`) with `ProductId`, `Quantity`, `PreviousStock`, `NewStock`, `UnitCost`, `ReferenceNote`, `PerformedByUserId`, and `TransactionDate`.

**Q62. What happens to stock when a sale is completed?**  
**A:** `BillingService.CreateSaleAndInvoiceAsync` automatically deducts the sold quantity from `Products.AvailableQuantity` and inserts a `"Sale"` record in `StockTransactions`.

---

### Section 8: Billing Staff, GST & Invoice Module

**Q63. How does the POS Billing screen (`/Billing`) work?**  
**A:** Billing Staff searches products, adds quantities to the `PosCart`, selects or quick-adds a customer, applies an optional discount, selects payment method (`Cash`, `UPI`, `Card`, `Bank Transfer`), chooses Intra-State or Inter-State GST, and clicks **Generate GST Invoice**.

**Q64. What is GST, CGST, SGST, and IGST?**  
**A:**
- **GST:** Goods and Services Tax.  
- **CGST & SGST:** Central GST (9%) and State GST (9%) applied on **Intra-State** sales (within the same state).  
- **IGST:** Integrated GST (18%) applied on **Inter-State** sales (between different states).

**Q65. How is GST calculated in `BillingService`?**  
**A:** First `taxableAmount = subtotal - discountAmount`. If `isInterState == true`, `IGST = taxableAmount * (IGSTRate / 100)`. Otherwise, `CGST = taxableAmount * (CGSTRate / 100)` and `SGST = taxableAmount * (SGSTRate / 100)`. `GrandTotal = taxableAmount + TotalGST`.

**Q66. Why did you use a database transaction (`BeginTransactionAsync`) in `BillingService`?**  
**A:** To ensure **atomicity**: stock deduction, `StockTransaction` logging, `Sale` creation, `SaleDetails` insertion, and `Invoice` generation either all succeed together or all roll back on any failure.

**Q67. How do you prevent duplicate invoice numbers?**  
**A:** `BillingService` generates `INV-ISO-YYYYMMDD-XXXXXX` using a random 6-character hex token and verifies uniqueness against `_context.Invoices.AnyAsync(i => i.InvoiceNumber == invoiceNumber)` before saving, backed by a unique index on `Invoices.InvoiceNumber`.

**Q68. How does Invoice Printing / PDF Download work?**  
**A:** `/Billing/Invoice/{id}` renders a clean Tax Invoice layout with `@media print` CSS rules hiding navigation bars (`.no-print`). Clicking **Print / Save as PDF** invokes `window.print()`.

**Q69. Can Billing Staff view a customer's past purchases?**  
**A:** Yes. On `/Billing/Customers`, clicking **View History** opens `/Billing/CustomerHistory/{id}` showing all past orders, items, and invoice links.

---

### Section 9: Sales Reports, Testing & Future Enhancements

**Q70. What types of Sales Reports are available in IsoTech?**  
**A:** Daily, Weekly, Monthly, and Yearly reports, custom date-range filtering, search by invoice/customer, summary KPI cards (Total Orders, Revenue, GST Collected, Discount), Sales Transaction History, Product-Wise Sales breakdown, and printable report view.

**Q71. How did you test the IsoTech project?**  
**A:** Through build verification (`dotnet build`), SQL Server schema/migration inspection, automated end-to-end HTTP/Cookie/CSRF integration tests, and live browser UI/console testing across desktop and mobile viewports.

**Q72. How many QA test cases were executed and what was the result?**  
**A:** **15 end-to-end QA test cases (`QA-01` to `QA-15`)** were executed and **all 15 passed** with 0 failed and 0 blocked tests.

**Q73. What bugs were found and fixed during QA?**  
**A:**
1. Synced EF Core tools (`dotnet-ef` 9.0.0) and regenerated `InitialCreate` so `__EFMigrationsHistory` is cleanly tracked in SQL Server.  
2. Adjusted `#quickViewModal` header/body padding in `_Layout.cshtml` so the row never overlapped the close button.

**Q74. What are the Future Enhancements of IsoTech?**  
**A:** Planned future enhancements (not yet implemented) are: **Barcode Scanner Support**, **Online Payment Integration (UPI/Razorpay)**, and **Mobile App Integration**.

---

### Section 10: Quick Rapid-Fire Viva Questions (Q75–Q105)

**Q75. What is `[ValidateAntiForgeryToken]`?** Prevents CSRF attacks by validating a hidden form token.  
**Q76. What is `[Authorize(Roles = "Admin")]`?** Restricts a controller or action to Admin users only.  
**Q77. What is `[NotMapped]` in EF Core?** Marks a C# property (like `DiscountPercentage`) so EF Core does not create a database column for it.  
**Q78. What is `Include()` in EF Core?** Performs eager loading of related navigation properties (SQL `JOIN`).  
**Q79. What is `AsQueryable()` used for?** Builds dynamic SQL `WHERE` filters before executing the query in SQL Server.  
**Q80. What is `TempData` in ASP.NET Core MVC?** Stores short-lived alert messages (like `"Success"` / `"Error"`) across a single redirect.  
**Q81. What is `ViewBag` vs `ViewData`?** Both pass extra data from Controller to View; `ViewBag` is dynamic, `ViewData` is a dictionary.  
**Q82. What is a Partial View?** A reusable `.cshtml` component such as `_ProductCard.cshtml` or `_DashboardNav.cshtml`.  
**Q83. What is `_Layout.cshtml`?** The master layout template containing the shared header, navbar, modal, and footer.  
**Q84. What is `wwwroot`?** The root folder for static files (`css`, `js`, `images`).  
**Q85. What is `appsettings.json`?** Stores configuration settings such as the SQL Server `DefaultConnection` string.  
**Q86. What does `MultipleActiveResultSets=true` mean?** Allows multiple active queries on the same SQL Server connection.  
**Q87. What is `async` and `await`?** Enables non-blocking asynchronous I/O for database and HTTP operations.  
**Q88. What is `Task<IActionResult>`?** The asynchronous return type of MVC controller actions.  
**Q89. What is `ModelState.IsValid`?** Checks whether incoming form data passed all `[Required]` and DataAnnotation validation rules.  
**Q90. What is `IFormFile`?** Represents an uploaded file (product image) in an HTTP `multipart/form-data` POST request.  
**Q91. What is `BCrypt`?** A slow, salted adaptive password-hashing algorithm resistant to brute-force attacks.  
**Q92. What is `ClaimTypes.Role`?** Stores the user's role inside their authentication cookie for `[Authorize]` checks.  
**Q93. What is `decimal(18,2)`?** SQL Server fixed-point data type used for currency to avoid floating-point rounding errors.  
**Q94. Why do we use `DbContextOptions<ApplicationDbContext>`?** Passes database provider (SQL Server) and connection string configuration into `DbContext`.  
**Q95. What is `OrderByDescending`?** LINQ method used to sort recent transactions or top-selling products newest/highest first.  
**Q96. What is `SumAsync`?** EF Core asynchronous aggregate method that executes SQL `SUM()` on the server.  
**Q97. What is `@media print` in CSS?** Applies print-only styles (hiding `.no-print` buttons/navbars) when printing an invoice or report.  
**Q98. What is `loading="lazy"` on `<img>`?** Defers loading off-screen product images until the user scrolls near them.  
**Q99. What is the difference between `StockOut` and `Sale` in `StockTransactions`?** `StockOut` is manual stock removal by Inventory Manager (e.g., damaged/returned); `Sale` is automatic deduction during POS billing.  
**Q100. Can two products have the same SKU?** No, `Products.SKU` has a unique index in SQL Server and is validated in `AdminController.CreateProduct`.  
**Q101. What happens if `appsettings.json` points to an empty SQL Server database?** On startup, `DbInitializer.InitializeAsync()` applies the EF Core migration and seeds all initial data automatically.  
**Q102. What is `IWebHostEnvironment`?** Provides the physical path to `wwwroot` (`WebRootPath`) for saving uploaded product images.  
**Q103. Why are product images stored locally in `wwwroot/images/products/`?** So they load fast and reliably without external hotlink failures or broken URLs.  
**Q104. How do you verify an invoice from the public homepage?** Click **Track Order** in the top bar (`/Home/TrackOrder`) and enter the invoice number.  
**Q105. What makes IsoTech a complete retail solution?** It combines a public electronics storefront, role-based staff security, real-time inventory control, atomic GST billing, and financial reporting in one ASP.NET Core MVC application.
