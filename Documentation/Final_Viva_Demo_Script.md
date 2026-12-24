# IsoTech – Final Viva & Live Project Demonstration Script

**Estimated Duration:** 10–15 Minutes  
**Pre-Demo Setup:** Run `dotnet run --project IsoTech.Web` (or press **F5** in Visual Studio) and open the application URL in Chrome/Edge.

---

### Step 1: Introduce the Project (Homepage `/`)
- **Action:** Show the **IsoTech** public homepage (`/`). Scroll slowly from the Top Announcement Bar to the Footer.
- **What to Say:** *"Good morning/afternoon. My project is **IsoTech – Mobile Shop Management System**, built with **ASP.NET Core MVC (.NET 9.0), C#, Microsoft SQL Server, Entity Framework Core, Bootstrap 5, and JavaScript**. It combines a public electronics storefront with a role-based internal management system. All 20 products across Best Sellers, Featured Smartphones, Smartwatches & Audio, and Accessories load dynamically from SQL Server."*
- **Quick Storefront Check:** Click **Quick View** (eye icon) on any product card, click **Add to Cart**, and point out the live cart badge update.

### Step 2: Explain the Login Page (`/Auth/Login`)
- **Action:** Click the **Account** icon in the top-right header (or **Login / Staff Portal** in the footer).
- **What to Say:** *"This is the IsoTech Staff Portal Login page. It supports login by Username or Email, validates passwords using BCrypt hashing, and routes users to their specific dashboard based on their role. Unauthorized access to restricted URLs redirects to `/Auth/AccessDenied`."*

### Step 3: Login as Admin
- **Action:** Enter `admin` / `<configured-via-user-secrets>` and click **Sign In**.
- **What to Say:** *"Logging in as Admin routes directly to `/Admin`, showing 6 real-time KPI cards: Total Products, Total Employees, Total Customers, Total Sales, Today's Sales, and Total Revenue, alongside Recent Transactions and Low Stock Alerts."*

### Step 4: Demonstrate Product Management (`/Admin/Products`)
- **Action:** Click **Products** in the dashboard nav bar, then click **+ Add Product** (`/Admin/CreateProduct`). Fill in a sample product (or edit an existing one) and save.
- **What to Say:** *"Admin can search, create, edit, and delete products, upload product images, set Purchase/MRP/Selling prices, and assign products to homepage sections. Duplicate SKUs are prevented, and products with historical sales are safely deactivated instead of deleted."*

### Step 5: Demonstrate Employee Management (`/Admin/Employees`)
- **Action:** Click **Employees** in the dashboard nav bar.
- **What to Say:** *"Here Admin manages store staff—creating employees with linked login accounts, assigning roles (`Admin`, `InventoryManager`, `BillingStaff`), updating salaries/designations, and activating or deactivating accounts."*
- **Action:** Click **Logout** from the top-right user dropdown.

### Step 6: Login as Inventory Manager
- **Action:** Open `/Auth/Login`, enter `inventory` / `<configured-via-user-secrets>`, and click **Sign In**.
- **What to Say:** *"Inventory Manager is routed to `/Inventory`, displaying Total Stock Units, Available Products, Low Stock Alerts, Out of Stock count, and Total Stock Value."*

### Step 7: Demonstrate Stock Management (`/Inventory/ManageStock`)
- **Action:** Click **Stock In/Out** (`/Inventory/ManageStock`), choose `Stock In`, enter quantity `5`, and click **Update**. Open **Stock History** (`/Inventory/History`).
- **What to Say:** *"Every Stock In, Stock Out, or Adjustment updates `Products.AvailableQuantity` inside a SQL Server transaction and records an audit entry in `StockTransactions`. Stock Out also prevents deducting more units than available."*

### Step 8: Demonstrate Low-Stock Alerts
- **Action:** Return to `/Inventory` and point to **Low & Out of Stock Alerts** (e.g., `Sony WH-1000XM5 Wireless ANC Headphones` with 3 units <= minimum level 5).
- **What to Say:** *"Each product has a configurable `MinimumStockLevel`. Any product at or below this threshold automatically triggers an alert here and on the Admin dashboard."*
- **Action:** Click **Logout**.

### Step 9: Login as Billing Staff
- **Action:** Open `/Auth/Login`, enter `billing` / `<configured-via-user-secrets>`, and click **Sign In**.
- **What to Say:** *"Billing Staff is routed to the POS Billing Counter (`/Billing`), which displays active GST rates (`CGST 9% + SGST 9%` or `IGST 18%`)."*

### Step 10: Select Products
- **Action:** Search for a product (e.g., `IsoTech Pro 65W`) in the POS table, enter quantity `1`, and click **+**.
- **What to Say:** *"Out-of-stock products are disabled automatically so unavailable items cannot be billed."*

### Step 11: Add Customer Details
- **Action:** Click **Quick Add Customer**, enter a customer's Name, Phone, City, and State, and click **Save Customer** (or select an existing customer from the dropdown).
- **What to Say:** *"We can quickly register walk-in customers or select returning customers. Their complete purchase history is accessible under `/Billing/Customers`."*

### Step 12: Generate an Invoice
- **Action:** Select **Payment Method** (`UPI` or `Cash`), optionally enter a discount, and click **Generate GST Invoice**.
- **What to Say:** *"Clicking Generate GST Invoice executes an atomic SQL Server transaction in `BillingService`: it validates stock, deducts `AvailableQuantity`, logs a `Sale` transaction in `StockTransactions`, calculates GST, and creates a unique `INV-ISO-YYYYMMDD-XXXXXX` invoice."*

### Step 13: Explain GST Calculation
- **Action:** Point to the Subtotal, CGST (9%), SGST (9%) (or IGST 18% if Inter-State was checked), and Grand Total on `/Billing/Invoice/{id}`.
- **What to Say:** *"GST rates are not hardcoded—they are loaded from the `GSTSettings` table, which Admin can configure anytime. Intra-state bills split tax into CGST + SGST, while inter-state bills apply IGST."*

### Step 14: Print the Invoice
- **Action:** Click **Print / Save as PDF** on `/Billing/Invoice/{id}` (show the print preview with `.no-print` buttons hidden, then cancel/close preview).

### Step 15: Show Sales Reports
- **Action:** Log out, log in as `admin` / `<configured-via-user-secrets>`, and open **Sales Reports** (`/Admin/Reports`). Switch period (`Daily` / `Monthly`) and click **Generate**.
- **What to Say:** *"Admin can view Daily, Weekly, Monthly, and Yearly sales reports, total GST collected, Product-Wise Sales breakdown, and print the report."*

### Step 16: Explain Database Tables
- **Action:** (Optional: Open SQL Server Object Explorer in Visual Studio or show Figure 3.6 ER Diagram in `IsoTech_Project_Report.pdf`).
- **What to Say:** *"The database `IsoTechMobileShopDb` has 13 application tables—`Roles`, `Users`, `Employees`, `Categories`, `Suppliers`, `Products`, `StockTransactions`, `Customers`, `GSTSettings`, `Sales`, `SaleDetails`, `Invoices`, and `WishlistItems`—connected by 12 foreign keys via EF Core Code First."*

### Step 17: Explain Project Architecture
- **Action:** Show Solution Explorer in Visual Studio (`Controllers/`, `Services/`, `Data/`, `Models/`, `Views/`).
- **What to Say:** *"IsoTech follows a clean Three-Tier MVC Architecture: Razor Views and Controllers in the Presentation Tier, `InventoryService`/`BillingService`/`ReportService` in the Business Logic Tier, and `ApplicationDbContext` with SQL Server in the Data Access Tier."*

### Step 18: Conclude the Demonstration
- **What to Say:** *"All 15 end-to-end QA test cases passed with zero build errors and zero warnings. Thank you—I am ready for your questions."*
