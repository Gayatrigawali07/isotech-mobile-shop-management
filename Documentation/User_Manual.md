# IsoTech – Staff User Manual

This manual provides step-by-step instructions for **Admin**, **Inventory Manager**, and **Billing Staff** users operating the **IsoTech – Mobile Shop Management System**.

---

## 1. Signing In to IsoTech Staff Portal
1. Open the IsoTech homepage (`/`).
2. Click the **Account** icon in the top-right navigation bar (or **Login / Staff Portal** in the footer) to open `/Auth/Login`.
3. Enter your **Username or Email** and **Password**, then click **Sign In**.
4. You will be automatically routed to your role-specific dashboard:
   - **Admin** &rarr; `/Admin`
   - **InventoryManager** &rarr; `/Inventory`
   - **BillingStaff** &rarr; `/Billing`
5. Attempting to access another role's restricted URL displays the **Access Denied** page (`/Auth/AccessDenied`).

---

## 2. Admin User Manual (`/Admin`)

### 2.1 Admin Dashboard (`/Admin`)
- Displays 6 KPI summary cards: **Total Products**, **Total Employees**, **Total Customers**, **Total Sales**, **Today's Sales**, and **Total Revenue**.
- Displays **Recent Transactions** (with quick links to view invoices) and **Low Stock Alerts**.

### 2.2 Managing Products (`/Admin/Products`)
- **Search:** Filter by product name, brand, or SKU.
- **Add Product (`/Admin/CreateProduct`):** Enter Name, SKU, Brand, Model, Category, Supplier, Homepage Section (`BestSeller`, `FeaturedSmartphone`, `SmartwatchAudio`, `AccessoryCharger`, or `General`), Stock Quantity, Purchase/Original/Selling Prices, Minimum Stock Alert, Description, and upload an image or provide an image path.
- **Edit / Delete:** Click **Edit** to update product details, or **Delete** to remove (or deactivate if historical sales exist).

### 2.3 Managing Employees & Roles (`/Admin/Employees`)
- **Add New Employee:** Fill out Full Name, Email, Phone, Designation, Salary, Login Username, Password, and Role (`Admin`, `InventoryManager`, or `BillingStaff`), then click **Create Employee & Login**.
- **Update Role / Status:** Change an employee's Role, Designation, Salary, or Active/Inactive status inline and click **Save**.

### 2.4 Categories & GST Settings
- **Categories (`/Admin/Categories`):** Add new product categories with optional slug, description, and image path.
- **GST Settings (`/Admin/GSTSettings`):** Configure active **CGST (%)**, **SGST (%)**, and **IGST (%)** rates used by the Billing module.

### 2.5 Sales & GST Reports (`/Admin/Reports`)
- Filter by **Period** (`Daily`, `Weekly`, `Monthly`, `Yearly`), **Start Date**, **End Date**, or **Search** (Invoice Number / Customer Name).
- View **Total Orders**, **Total Revenue**, **Total GST Collected**, **Total Discount**, **Sales Transaction History**, and **Product-Wise Sales**.
- Click **Print Report** to print or save as PDF.

---

## 3. Inventory Manager User Manual (`/Inventory`)

### 3.1 Inventory Dashboard (`/Inventory`)
- View **Total Stock Units**, **Available Products**, **Low Stock Alerts**, **Out of Stock** count, and **Total Stock Value** (calculated at purchase price).
- Review **Low & Out of Stock Alerts** and **Recent Stock Movements**.

### 3.2 Stock In / Stock Out & Alert Levels (`/Inventory/ManageStock`)
- **Set Minimum Stock Alert:** Enter the desired threshold in the **Min Alert Level** column and click **Set**.
- **Adjust Stock:** Choose `Stock In`, `Stock Out`, or `Set Exact` (`Adjustment`), enter **Quantity**, **Unit Cost**, and an optional **Note / Ref**, then click **Update**.
  - *Note:* `Stock Out` prevents deducting more units than currently available.

### 3.3 Stock Transaction History (`/Inventory/History`)
- View the complete chronological audit log of every `StockIn`, `StockOut`, `Sale`, and `Adjustment` event with previous stock, new stock, note, and staff member.

---

## 4. Billing Staff User Manual (`/Billing`)

### 4.1 POS Billing Counter (`/Billing`)
1. Search products by name, brand, or SKU on the left panel.
2. Enter quantity and click **+** to add items to the **Current Bill** (out-of-stock items are disabled).
3. Select an existing **Customer** from the dropdown, or click **Quick Add Customer** to register a new customer immediately.
4. Optionally enter a **Discount (₹)**, choose **Payment Method** (`Cash`, `UPI`, `Card`, `Bank Transfer`), and check **Inter-State Supply** if **IGST** applies instead of **CGST + SGST**.
5. Click **Generate GST Invoice**. The system atomically deducts stock, records the sale, generates a unique `INV-ISO-...` number, and opens the Tax Invoice.

### 4.2 Printing / Saving Invoice as PDF (`/Billing/Invoice/{id}`)
- On the Tax Invoice page, click **Print / Save as PDF** (uses browser print dialog; select **Save as PDF** to export).

### 4.3 Customer Management & History (`/Billing/Customers`)
- Add new customers with optional GSTIN.
- Click **View History** on any customer row to open `/Billing/CustomerHistory/{id}` and view all past purchases and invoices.
