# IsoTech Mobile Shop Management System — Live Project Testing Report

**Test Date:** 2026-12-24 | **Environment:** `http://localhost:5098` (1440x900) | **Result:** 24/24 Test Cases Passed

| Module | ID | Functionality | Route | Expected | Actual | Status |
|---|---|---|---|---|---|---|
| Home/Auth | TC-01 | Home Page Load | `/` | Products load from SQL Server DB cleanly | HTTP 200, 30 products loaded across sections, 0 console errors | **PASS** |
| Home/Auth | TC-02 | Invalid Staff Login | `/Auth/Login` | Reject wrong password with inline error | Displayed: 'Invalid username/email or password.' | **PASS** |
| Home/Auth | TC-03 | Admin Login & Redirect | `/Auth/Login -> /Admin` | Redirect Admin to /Admin | Signed in as Aarav Deshmukh (Admin), redirected to /Admin | **PASS** |
| Admin | TC-04 | Admin Dashboard KPIs | `/Admin` | KPI cards, chart, recent sales & alerts load | 30 products, 3 employees, 3 customers, ₹98,410 revenue, chart rendered | **PASS** |
| Admin | TC-05 | Product Search Filter | `/Admin/Products?q=iPhone` | Filter table by keyword | Filtered 30 products down to 5 iPhone rows | **PASS** |
| Admin | TC-06 | Create & Delete Product | `/Admin/CreateProduct` | Create temp product then delete cleanly | Created 'QA Temp Charger', verified in list, deleted back to 30 | **PASS** |
| Admin | TC-07 | Manage Categories | `/Admin/Categories` | Display category form and active list | 10 active categories rendered cleanly | **PASS** |
| Admin | TC-08 | Manage Employees | `/Admin/Employees` | Display employee form and staff roster | 3 staff records rendered (Admin, InventoryManager, BillingStaff) | **PASS** |
| Admin | TC-09 | GST Settings | `/Admin/GSTSettings` | Display CGST/SGST/IGST configuration | Rendered 9.00% CGST, 9.00% SGST, 18.00% IGST | **PASS** |
| Admin | TC-10 | Sales Reports & CSV | `/Admin/Reports` | Filter period/search and download CSV | Filtered to 1 order; downloaded IsoTech_Sales_Report.csv (214 bytes) | **PASS** |
| Admin | TC-11 | Admin Logout & Guard | `/Auth/Logout -> /Admin` | End session and block /Admin | Redirected to /; revisiting /Admin redirected to /Auth/Login | **PASS** |
| Inventory | TC-12 | Inventory Login | `/Auth/Login -> /Inventory` | Redirect InventoryManager to /Inventory | Signed in as Priya Kulkarni (Inventory Manager) | **PASS** |
| Inventory | TC-13 | Inventory Dashboard | `/Inventory` | KPI cards, donut chart, low stock alerts | 519 units, 30 SKUs, 1 Low Stock (Sony XM5: 3), ₹14,438,850 valuation | **PASS** |
| Inventory | TC-14 | RBAC Guard (/Admin) | `/Admin` | Block InventoryManager from /Admin | Redirected to /Auth/AccessDenied?ReturnUrl=%2FAdmin | **PASS** |
| Inventory | TC-15 | Manage Stock Search | `/Inventory/ManageStock?q=Charger` | Filter stock rows by product | Filtered to 1 row: IsoTech Pro 65W GaN Dual USB-C Fast Charger (38) | **PASS** |
| Inventory | TC-16 | Stock In (+1) & Out (-1) | `/Inventory/AdjustStock` | Update stock atomically & restore | 38 -> 39 ('QA Test In'), then 39 -> 38 ('QA Test Out') | **PASS** |
| Inventory | TC-17 | Stock History Log | `/Inventory/History` | Audit log records both movements | Both StockIn (+1) & StockOut (-1) rows appeared at top | **PASS** |
| Inventory | TC-18 | Inventory Logout | `/Auth/Logout` | End session and guard /Inventory | Redirected to /; revisiting /Inventory redirected to /Auth/Login | **PASS** |
| Billing | TC-19 | Billing Login & POS | `/Auth/Login -> /Billing` | Redirect BillingStaff to /Billing | Signed in as RohanPatil; 30 products & POS cart loaded | **PASS** |
| Billing | TC-20 | RBAC Guard (/Admin) | `/Admin` | Block BillingStaff from /Admin | Redirected to /Auth/AccessDenied?ReturnUrl=%2FAdmin | **PASS** |
| Billing | TC-21 | POS Search & Cart | `/Billing?q=iPhone+15` | Add/remove item updates subtotal | Added iPhone 15 (₹69,900), enabled Generate button, removed cleanly | **PASS** |
| Billing | TC-22 | Customer Records | `/Billing/Customers` | List customers and add form | 3 customers rendered with order counts | **PASS** |
| Billing | TC-23 | Customer History & A4 Invoice | `/Billing/Invoice/1` | View history & A4 GST invoice | INV-ISO-20261216-0001 rendered ₹72,399 + CGST ₹6,515.91 + SGST ₹6,515.91 = ₹85,430.82 | **PASS** |
| Billing | TC-24 | Billing Logout | `/Auth/Logout` | End session and guard /Billing | Redirected to /; revisiting /Billing redirected to /Auth/Login | **PASS** |

## Identified UX / Validation Findings & Suggested Solutions

- **Admin /CreateProduct**: ImageUrl has server-side [Required] validation without an HTML required attribute or visible asp-validation-for message, causing silent re-render if blank. *Suggested Fix:* Add asp-validation-for="ImageUrl" and default fallback image handling.
- **Admin /Products**: At 1440x900, the Delete button in the Actions column is slightly clipped horizontally inside the table container. *Suggested Fix:* Add table-responsive padding or compact action button icons.
- **Inventory /Inventory**: Slight visual overlap between the ₹ currency icon and the 'Stock Valuation' KPI card label. *Suggested Fix:* Increase right padding or adjust icon position in Views/Inventory/Index.cshtml.
- **Billing /Billing**: POS cart displays 'CGST + SGST: Calculated on Generate' rather than a live rupee preview prior to clicking Generate GST Invoice. *Suggested Fix:* Add a client-side JS preview calculation for Subtotal × 18% GST.
- **Auth /Logout & /Login**: GET /Auth/Logout returns 405 Method Not Allowed (POST required), and concurrent tabs rotating antiforgery cookies return 400 on stale forms. *Suggested Fix:* Expected security behavior (CSRF protection); document clearly for users.
