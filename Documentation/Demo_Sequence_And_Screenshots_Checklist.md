# IsoTech – Project Demonstration Sequence & Required Screenshots

---

## Part A: Live Project Demonstration Sequence (10–12 Minutes)

### Step 1: Public E-Commerce Storefront (`/`)
1. Open `IsoTech` homepage and scroll top-to-bottom to show the single continuous layout:
   - Top Announcement Bar & Sticky Navigation Bar
   - Hero Banner + Top Brands + Limited Time Offers Countdown
   - Shopping Benefits & Explore Our Latest Collections
   - Promotional Banners & Customer Testimonial
   - Best Sellers This Week, Featured Smartphones, Smartwatches & Audio, Mobile Accessories & Chargers
   - Complete Dark Navy Footer
2. Click **Quick View** (eye icon) on a product card, then click **Add to Cart** to show live AJAX cart badge update.
3. Open **Shop** (`/Shop`), demonstrate search (`iPhone`) and category/brand filtering, and open **Product Details** (`/Shop/Details/1`).
4. Open **Track Order** (`/Home/TrackOrder`) and search `INV-ISO-20261216-0001`.

### Step 2: Authentication & Role-Based Access Control (`/Auth/Login`)
1. Show `/Auth/Login` and attempt to open `/Admin` while logged out (redirects to Login).
2. Log in as **Billing Staff** (`billing` / `<configured-via-user-secrets>`), then try navigating to `/Admin` to demonstrate **Access Denied** (`/Auth/AccessDenied`).

### Step 3: Billing Staff POS, GST & Invoice Printing (`/Billing`)
1. Search a product in the POS table, add it to the Current Bill, select a customer (or Quick Add Customer), and generate an invoice.
2. Show the generated **Tax Invoice** (`/Billing/Invoice/{id}`) with unique `INV-ISO-...` number, CGST + SGST breakdown, and click **Print / Save as PDF**.
3. Open **Customers** (`/Billing/Customers`) &rarr; **View History** to show the newly recorded sale.

### Step 4: Inventory Manager Stock & Alerts (`/Inventory`)
1. Log out and log in as **Inventory Manager** (`inventory` / `<configured-via-user-secrets>`).
2. Show the **Inventory Dashboard** KPIs, **Low & Out of Stock Alerts**, and **Recent Stock Movements** (including the automatic `Sale` deduction from Step 3!).
3. Open **Manage Stock** (`/Inventory/ManageStock`) and perform a `Stock In` (+5) operation, then verify it in **Stock History** (`/Inventory/History`).

### Step 5: Admin Dashboard, CRUD & Sales Reports (`/Admin`)
1. Log out and log in as **Admin** (`admin` / `<configured-via-user-secrets>`).
2. Show the **Admin Dashboard** KPIs (updated Today's Sales and Total Revenue).
3. Open **Products** (`/Admin/Products`), **Employees** (`/Admin/Employees`), and **GST Settings** (`/Admin/GSTSettings`).
4. Open **Sales Reports** (`/Admin/Reports`), filter by period/date, and show **Total GST Collected**, **Product-Wise Sales**, and **Print Report**.

---

## Part B: List of Screenshots Required for the Final Printed Report

Capture and label the following screenshots in the printed academic report:

1. **Fig 1.1:** Public Homepage – Top Bar, Navigation, Hero Banner & Limited Time Offers
2. **Fig 1.2:** Public Homepage – Collections, Promotional Banners & Best Sellers This Week
3. **Fig 1.3:** Public Homepage – Featured Smartphones, Smartwatches & Audio, Accessories & Footer
4. **Fig 2.1:** Quick View Modal & Shopping Cart Page (`/Shop/Cart`)
5. **Fig 2.2:** Shop Filter Page (`/Shop`) & Product Details Page (`/Shop/Details/1`)
6. **Fig 2.3:** Order Tracking Result (`/Home/TrackOrder`)
7. **Fig 3.1:** IsoTech Staff Portal Login Page (`/Auth/Login`) & Access Denied Page (`/Auth/AccessDenied`)
8. **Fig 4.1:** Admin Dashboard (`/Admin`)
9. **Fig 4.2:** Admin Manage Products (`/Admin/Products`) & Add/Edit Product Form
10. **Fig 4.3:** Admin Manage Employees & Roles (`/Admin/Employees`)
11. **Fig 4.4:** Admin Configurable GST Settings (`/Admin/GSTSettings`)
12. **Fig 4.5:** Admin Sales & GST Reports (`/Admin/Reports`)
13. **Fig 5.1:** Inventory Manager Dashboard (`/Inventory`) with Low Stock Alerts
14. **Fig 5.2:** Inventory Stock In / Stock Out & Minimum Alert Management (`/Inventory/ManageStock`)
15. **Fig 5.3:** Inventory Stock Transaction History (`/Inventory/History`)
16. **Fig 6.1:** Billing Staff POS Counter (`/Billing`)
17. **Fig 6.2:** Generated GST Tax Invoice (`/Billing/Invoice/{id}`)
18. **Fig 6.3:** Customer Records & Purchase History (`/Billing/CustomerHistory/{id}`)
19. **Fig 7.1:** SQL Server Object Explorer / SSMS showing `IsoTechMobileShopDb` tables
