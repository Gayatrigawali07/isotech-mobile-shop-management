# IsoTech – SQL Server Database Backup & Restore Guide

This guide explains how to back up and restore the **IsoTechMobileShopDb** SQL Server database for academic submission, migration to another machine, or disaster recovery.

---

## Database Connection Details
- **Server (Default LocalDB):** `(localdb)\mssqllocaldb`
- **Database Name:** `IsoTechMobileShopDb`
- **Schema Creation Method:** Entity Framework Core Code First (`20261216201108_InitialCreate`) + `DbInitializer` seeding.

---

## 1. Creating a `.bak` Backup via `sqlcmd` (Command Line)

1. Ensure the LocalDB instance is running:
   ```powershell
   sqllocaldb start mssqllocaldb
   ```
2. Create a backup folder (e.g., `C:\Backups`) and run `BACKUP DATABASE`:
   ```powershell
   mkdir C:\Backups -Force
   sqlcmd -S "(localdb)\mssqllocaldb" -Q "BACKUP DATABASE [IsoTechMobileShopDb] TO DISK = N'C:\Backups\IsoTechMobileShopDb.bak' WITH FORMAT, INIT, NAME = N'IsoTechMobileShopDb-Full Backup';"
   ```
3. Verify the backup file `C:\Backups\IsoTechMobileShopDb.bak` was created.

---

## 2. Creating a `.bak` Backup via SQL Server Management Studio (SSMS)

1. Open **SQL Server Management Studio (SSMS)** and connect to `(localdb)\mssqllocaldb` (Windows Authentication).
2. Expand **Databases** &rarr; right-click **IsoTechMobileShopDb** &rarr; **Tasks** &rarr; **Back Up...**
3. Confirm **Backup type** is **Full** and **Destination** is **Disk**.
4. Click **Add...** to choose a destination `.bak` path (e.g., `C:\Backups\IsoTechMobileShopDb.bak`).
5. Click **OK** to complete the backup.

---

## 3. Restoring the Database on Another Machine

### Option A: Restore from `.bak` via `sqlcmd`
```powershell
sqlcmd -S "(localdb)\mssqllocaldb" -Q "RESTORE DATABASE [IsoTechMobileShopDb] FROM DISK = N'C:\Backups\IsoTechMobileShopDb.bak' WITH REPLACE;"
```
*(If restoring to a different user profile folder, use `RESTORE FILELISTONLY` to inspect logical file names and `WITH MOVE` to target the new `.mdf` / `.ldf` paths.)*

### Option B: Fresh Recreation via EF Core Migrations (Recommended for Clean Submission)
If moving to a new machine with `.NET 9 SDK` and `LocalDB` installed, simply run:
```powershell
dotnet ef database update --project IsoTech.Web
dotnet run --project IsoTech.Web
```
`DbInitializer` will automatically seed all roles, staff accounts, categories, suppliers, 20 products, customers, GST settings, and initial invoice data.
