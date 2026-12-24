# IsoTech – Screenshot Organization & Final Backup Guide

---

## Part 1: Required Application Screenshots Checklist

*(Capture actual screenshots while running `IsoTech.Web` locally—do not use mockups or fake screenshots.)*

| # | Screenshot Name | Route / Action to Capture | Suggested Filename |
|---|---|---|---|
| 1 | **Home Page** | `/` (full/hero + product sections) | `01_Home_Page.png` |
| 2 | **Shopping Cart** | `/Shop/Cart` (with at least 1 product added) | `02_Shopping_Cart.png` |
| 3 | **Login Page** | `/Auth/Login` | `03_Login_Page.png` |
| 4 | **Admin Dashboard** | `/Admin` (logged in as `admin`) | `04_Admin_Dashboard.png` |
| 5 | **Product Management** | `/Admin/Products` | `05_Product_Management.png` |
| 6 | **Employee Management** | `/Admin/Employees` | `06_Employee_Management.png` |
| 7 | **Inventory Dashboard** | `/Inventory` (logged in as `inventory`) | `07_Inventory_Dashboard.png` |
| 8 | **Low Stock Alerts** | `/Inventory` (Low & Out of Stock Alerts panel) | `08_Low_Stock_Alerts.png` |
| 9 | **Stock Management** | `/Inventory/ManageStock` | `09_Stock_Management.png` |
| 10 | **Billing Dashboard (POS)** | `/Billing` (logged in as `billing`) | `10_Billing_Dashboard.png` |
| 11 | **Customer Management** | `/Billing/Customers` | `11_Customer_Management.png` |
| 12 | **GST Invoice** | `/Billing/Invoice/1` (or newly generated invoice) | `12_GST_Invoice.png` |
| 13 | **Sales Reports** | `/Admin/Reports` | `13_Sales_Reports.png` |
| 14 | **Database Tables** | Visual Studio SQL Server Object Explorer / SSMS (`IsoTechMobileShopDb`) | `14_Database_Tables.png` |
| 15 | **Application Running in Browser** | Browser window showing `http://localhost:...` + IsoTech UI | `15_App_Running_Browser.png` |

---

## Part 2: Final Backup Instructions

### 1. Complete Project ZIP Backup
1. Close Visual Studio or any running `dotnet run` processes so `bin/`, `obj/`, and `.mdf` files are unlocked.
2. Right-click the root project folder (`New IsoTech project`) &rarr; **Compress to ZIP file** (or run in PowerShell):
   ```powershell
   Compress-Archive -Path "c:\Users\Asus\Downloads\New\mobile shop management system class project\New IsoTech project\*" -DestinationPath "C:\Backups\IsoTech_Complete_Project_2026.zip" -Force
   ```

### 2. SQL Server `.bak` Database Backup
Run in PowerShell to create a full SQL Server backup of `IsoTechMobileShopDb`:
```powershell
mkdir C:\Backups -Force
sqllocaldb start mssqllocaldb
sqlcmd -S "(localdb)\mssqllocaldb" -Q "BACKUP DATABASE [IsoTechMobileShopDb] TO DISK = N'C:\Backups\IsoTechMobileShopDb.bak' WITH FORMAT, INIT, NAME = N'IsoTechMobileShopDb-Full';"
```
*(See `Documentation/SQL_Server_Backup_And_Restore_Guide.md` for SSMS steps and restore commands.)*

### 3. Documentation Backup
Copy the entire `Documentation\` folder to your submission drive / Google Drive / USB:
- `IsoTech_Project_Report.pdf` (print-ready 21-page academic report)
- `IsoTech_Complete_Project_Documentation.md`
- `Viva_Questions_And_Answers.md`
- `Final_Viva_Demo_Script.md`
- `IsoTech_Project_Presentation.md`
- `User_Manual.md`
- `README.md`
- `SQL_Server_Backup_And_Restore_Guide.md`
- `Demo_Sequence_And_Screenshots_Checklist.md`
- `Screenshot_And_Backup_Guide.md`
- `Final_Submission_Checklist.md`

### 4. Recommended Final Submission Folder Organization
```text
IsoTech_Final_Submission/
├── 01_Source_Code/               # IsoTech_Complete_Project_2026.zip
├── 02_Database_Backup/           # IsoTechMobileShopDb.bak + IsoTech_SQLServer_Setup.sql
├── 03_Project_Report/            # IsoTech_Project_Report.pdf + .md
├── 04_Presentation_And_Viva/     # IsoTech_Project_Presentation.md + Viva_Questions_And_Answers.md + Final_Viva_Demo_Script.md
└── 05_Screenshots/               # 01_Home_Page.png ... 15_App_Running_Browser.png
```
