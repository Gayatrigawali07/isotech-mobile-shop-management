-- IsoTech - Mobile Shop Management System
-- SQL Server Database Setup Script (Reference for IsoTechMobileShopDb)
-- Note: Entity Framework Core Code First automatically creates & seeds these tables on startup.

IF DB_ID(N'IsoTechMobileShopDb') IS NULL
BEGIN
    CREATE DATABASE [IsoTechMobileShopDb];
END
GO

USE [IsoTechMobileShopDb];
GO

-- Core Tables (14 Application Tables + 1 EF Core Migration History Table = 15 Base Tables):
-- 1. Roles
-- 2. Users
-- 3. Employees
-- 4. Categories
-- 5. Suppliers
-- 6. Products
-- 7. StockTransactions
-- 8. Customers
-- 9. GSTSettings
-- 10. Sales
-- 11. SaleDetails
-- 12. Invoices
-- 13. WishlistItems
-- 14. ContactMessages (Added via migration 20261223191904_AddContactMessages)
-- 15. __EFMigrationsHistory (EF Core migration tracking)

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO
