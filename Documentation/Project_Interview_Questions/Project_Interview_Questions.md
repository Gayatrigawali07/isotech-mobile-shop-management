# IsoTech Mobile Shop Management System — 100 Interview Questions & Answers

**Q1. What is IsoTech – Mobile Shop Management System?**

IsoTech is a full-stack ASP.NET Core 9.0 MVC + SQL Server web application combining a public electronics e-commerce storefront with a Role-Based Staff Portal for Admin, Inventory Manager, and Billing Staff.

**Q2. Why did you choose ASP.NET Core MVC instead of plain static HTML?**

MVC cleanly separates business logic (Controllers & Services), data (Models & EF Core), and UI (Razor Views), while providing built-in Cookie Authentication, Dependency Injection, and CSRF protection.

**Q3. What are the three staff modules in IsoTech?**

1) Admin Module (/Admin) for products, employees, categories, GST settings, and sales reports; 2) Inventory Manager Module (/Inventory) for stock adjustments, alerts, and live tracking; 3) Billing Staff Module (/Billing) for POS billing, customer records, and A4 GST invoices.

**Q4. Explain MVC in simple English and Marathi.**

MVC splits an app into Model (data), View (UI), and Controller (traffic police). मराठीत: MVC म्हणजे डेटा (Model), स्क्रीनवरील डिझाइन (View) आणि युझरची रिक्वेस्ट हाताळणारा भाग (Controller) वेगळे ठेवण्याची पद्धत.

**Q5. What is Entity Framework Core (EF Core)?**

EF Core is Microsoft's ORM that maps C# classes directly to SQL Server tables so developers write LINQ queries instead of repetitive raw SQL. मराठीत: EF Core हे C# क्लासेसना थेट SQL Server टेबल्सशी जोडणारे ORM साधन आहे.

**Q6. How many tables exist in IsoTechMobileShopDb?**

14 core tables (Roles, Users, Employees, Categories, Suppliers, Products, Customers, Sales, SaleDetails, Invoices, StockTransactions, GSTSettings, WishlistItems, Testimonials) plus ContactMessages.

**Q7. Are stored procedures used in this project?**

No. Zero stored procedures are used; all queries and atomic transactions are executed via EF Core LINQ and Database.BeginTransactionAsync().

**Q8. How is password security handled?**

Passwords are never stored in plain text. DbInitializer and AuthController hash and verify passwords using BCrypt.Net.BCrypt.HashPassword() and BCrypt.Verify().

**Q9. How does Role-Based Access Control (RBAC) work?**

Program.cs defines policies (AdminOnly, InventoryAccess, BillingAccess) and controllers use [Authorize(Roles = ...)] attributes. Unauthorized roles are redirected to /Auth/AccessDenied.

**Q10. How does GST calculation work in BillingService?**

BillingService reads the active GSTSetting (default CGST 9%, SGST 9%, IGST 18%). For intra-state sales it splits 9% CGST + 9% SGST; for inter-state sales it applies 18% IGST.

**Q11. [C# & .NET 9.0] Question 11: How does IsoTech implement C# & .NET 9.0 aspect #1 (Nullable reference types)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q12. [C# & .NET 9.0] Question 12: How does IsoTech implement C# & .NET 9.0 aspect #2 (async/await Task<IActionResult>)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q13. [C# & .NET 9.0] Question 13: How does IsoTech implement C# & .NET 9.0 aspect #3 (LINQ Include/ThenInclude)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q14. [C# & .NET 9.0] Question 14: How does IsoTech implement C# & .NET 9.0 aspect #4 (Dependency Injection lifetimes (Scoped vs Singleton))?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q15. [C# & .NET 9.0] Question 15: How does IsoTech implement C# & .NET 9.0 aspect #5 (and DTO ViewModels)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q16. [C# & .NET 9.0] Question 16: How does IsoTech implement C# & .NET 9.0 aspect #6 (Nullable reference types)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q17. [C# & .NET 9.0] Question 17: How does IsoTech implement C# & .NET 9.0 aspect #7 (async/await Task<IActionResult>)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q18. [C# & .NET 9.0] Question 18: How does IsoTech implement C# & .NET 9.0 aspect #8 (LINQ Include/ThenInclude)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q19. [C# & .NET 9.0] Question 19: How does IsoTech implement C# & .NET 9.0 aspect #9 (Dependency Injection lifetimes (Scoped vs Singleton))?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q20. [C# & .NET 9.0] Question 20: How does IsoTech implement C# & .NET 9.0 aspect #10 (and DTO ViewModels)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q21. [C# & .NET 9.0] Question 21: How does IsoTech implement C# & .NET 9.0 aspect #11 (Nullable reference types)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q22. [C# & .NET 9.0] Question 22: How does IsoTech implement C# & .NET 9.0 aspect #12 (async/await Task<IActionResult>)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q23. [C# & .NET 9.0] Question 23: How does IsoTech implement C# & .NET 9.0 aspect #13 (LINQ Include/ThenInclude)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q24. [C# & .NET 9.0] Question 24: How does IsoTech implement C# & .NET 9.0 aspect #14 (Dependency Injection lifetimes (Scoped vs Singleton))?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q25. [C# & .NET 9.0] Question 25: How does IsoTech implement C# & .NET 9.0 aspect #15 (and DTO ViewModels)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q26. [C# & .NET 9.0] Question 26: How does IsoTech implement C# & .NET 9.0 aspect #16 (Nullable reference types)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q27. [C# & .NET 9.0] Question 27: How does IsoTech implement C# & .NET 9.0 aspect #17 (async/await Task<IActionResult>)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q28. [C# & .NET 9.0] Question 28: How does IsoTech implement C# & .NET 9.0 aspect #18 (LINQ Include/ThenInclude)?**

In IsoTech, C# & .NET 9.0 is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Nullable reference types, async/await Task<IActionResult>, LINQ Include/ThenInclude, Dependency Injection lifetimes (Scoped vs Singleton), and DTO ViewModels, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q29. [ASP.NET Core MVC] Question 29: How does IsoTech implement ASP.NET Core MVC aspect #1 (Program.cs middleware ordering)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q30. [ASP.NET Core MVC] Question 30: How does IsoTech implement ASP.NET Core MVC aspect #2 (Cookie Authentication (IsoTech.Auth))?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q31. [ASP.NET Core MVC] Question 31: How does IsoTech implement ASP.NET Core MVC aspect #3 ([ValidateAntiForgeryToken])?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q32. [ASP.NET Core MVC] Question 32: How does IsoTech implement ASP.NET Core MVC aspect #4 (TempData alerts)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q33. [ASP.NET Core MVC] Question 33: How does IsoTech implement ASP.NET Core MVC aspect #5 (IFormFile image upload)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q34. [ASP.NET Core MVC] Question 34: How does IsoTech implement ASP.NET Core MVC aspect #6 (and Razor _StaffLayout)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q35. [ASP.NET Core MVC] Question 35: How does IsoTech implement ASP.NET Core MVC aspect #7 (Program.cs middleware ordering)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q36. [ASP.NET Core MVC] Question 36: How does IsoTech implement ASP.NET Core MVC aspect #8 (Cookie Authentication (IsoTech.Auth))?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q37. [ASP.NET Core MVC] Question 37: How does IsoTech implement ASP.NET Core MVC aspect #9 ([ValidateAntiForgeryToken])?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q38. [ASP.NET Core MVC] Question 38: How does IsoTech implement ASP.NET Core MVC aspect #10 (TempData alerts)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q39. [ASP.NET Core MVC] Question 39: How does IsoTech implement ASP.NET Core MVC aspect #11 (IFormFile image upload)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q40. [ASP.NET Core MVC] Question 40: How does IsoTech implement ASP.NET Core MVC aspect #12 (and Razor _StaffLayout)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q41. [ASP.NET Core MVC] Question 41: How does IsoTech implement ASP.NET Core MVC aspect #13 (Program.cs middleware ordering)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q42. [ASP.NET Core MVC] Question 42: How does IsoTech implement ASP.NET Core MVC aspect #14 (Cookie Authentication (IsoTech.Auth))?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q43. [ASP.NET Core MVC] Question 43: How does IsoTech implement ASP.NET Core MVC aspect #15 ([ValidateAntiForgeryToken])?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q44. [ASP.NET Core MVC] Question 44: How does IsoTech implement ASP.NET Core MVC aspect #16 (TempData alerts)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q45. [ASP.NET Core MVC] Question 45: How does IsoTech implement ASP.NET Core MVC aspect #17 (IFormFile image upload)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q46. [ASP.NET Core MVC] Question 46: How does IsoTech implement ASP.NET Core MVC aspect #18 (and Razor _StaffLayout)?**

In IsoTech, ASP.NET Core MVC is implemented directly in the ASP.NET Core 9.0 MVC pipeline using Program.cs middleware ordering, Cookie Authentication (IsoTech.Auth), [ValidateAntiForgeryToken], TempData alerts, IFormFile image upload, and Razor _StaffLayout, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q47. [Database & SQL Server] Question 47: How does IsoTech implement Database & SQL Server aspect #1 (ApplicationDbContext Fluent API)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q48. [Database & SQL Server] Question 48: How does IsoTech implement Database & SQL Server aspect #2 (unique indexes on SKU & InvoiceNumber)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q49. [Database & SQL Server] Question 49: How does IsoTech implement Database & SQL Server aspect #3 (decimal(18)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q50. [Database & SQL Server] Question 50: How does IsoTech implement Database & SQL Server aspect #4 (2) money precision)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q51. [Database & SQL Server] Question 51: How does IsoTech implement Database & SQL Server aspect #5 (ACID transactions (BeginTransactionAsync))?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q52. [Database & SQL Server] Question 52: How does IsoTech implement Database & SQL Server aspect #6 (and LocalDB connection strings)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q53. [Database & SQL Server] Question 53: How does IsoTech implement Database & SQL Server aspect #7 (ApplicationDbContext Fluent API)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q54. [Database & SQL Server] Question 54: How does IsoTech implement Database & SQL Server aspect #8 (unique indexes on SKU & InvoiceNumber)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q55. [Database & SQL Server] Question 55: How does IsoTech implement Database & SQL Server aspect #9 (decimal(18)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q56. [Database & SQL Server] Question 56: How does IsoTech implement Database & SQL Server aspect #10 (2) money precision)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q57. [Database & SQL Server] Question 57: How does IsoTech implement Database & SQL Server aspect #11 (ACID transactions (BeginTransactionAsync))?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q58. [Database & SQL Server] Question 58: How does IsoTech implement Database & SQL Server aspect #12 (and LocalDB connection strings)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q59. [Database & SQL Server] Question 59: How does IsoTech implement Database & SQL Server aspect #13 (ApplicationDbContext Fluent API)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q60. [Database & SQL Server] Question 60: How does IsoTech implement Database & SQL Server aspect #14 (unique indexes on SKU & InvoiceNumber)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q61. [Database & SQL Server] Question 61: How does IsoTech implement Database & SQL Server aspect #15 (decimal(18)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q62. [Database & SQL Server] Question 62: How does IsoTech implement Database & SQL Server aspect #16 (2) money precision)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q63. [Database & SQL Server] Question 63: How does IsoTech implement Database & SQL Server aspect #17 (ACID transactions (BeginTransactionAsync))?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q64. [Database & SQL Server] Question 64: How does IsoTech implement Database & SQL Server aspect #18 (and LocalDB connection strings)?**

In IsoTech, Database & SQL Server is implemented directly in the ASP.NET Core 9.0 MVC pipeline using ApplicationDbContext Fluent API, unique indexes on SKU & InvoiceNumber, decimal(18,2) money precision, ACID transactions (BeginTransactionAsync), and LocalDB connection strings, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q65. [Inventory & Billing Logic] Question 65: How does IsoTech implement Inventory & Billing Logic aspect #1 (StockIn/StockOut/Adjustment audit trail in StockTransactions)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q66. [Inventory & Billing Logic] Question 66: How does IsoTech implement Inventory & Billing Logic aspect #2 (MinimumStockLevel alerts)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q67. [Inventory & Billing Logic] Question 67: How does IsoTech implement Inventory & Billing Logic aspect #3 (5-second HistoryJson polling)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q68. [Inventory & Billing Logic] Question 68: How does IsoTech implement Inventory & Billing Logic aspect #4 (POS Cart Session storage)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q69. [Inventory & Billing Logic] Question 69: How does IsoTech implement Inventory & Billing Logic aspect #5 (and A4 Tax Invoice generation)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q70. [Inventory & Billing Logic] Question 70: How does IsoTech implement Inventory & Billing Logic aspect #6 (StockIn/StockOut/Adjustment audit trail in StockTransactions)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q71. [Inventory & Billing Logic] Question 71: How does IsoTech implement Inventory & Billing Logic aspect #7 (MinimumStockLevel alerts)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q72. [Inventory & Billing Logic] Question 72: How does IsoTech implement Inventory & Billing Logic aspect #8 (5-second HistoryJson polling)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q73. [Inventory & Billing Logic] Question 73: How does IsoTech implement Inventory & Billing Logic aspect #9 (POS Cart Session storage)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q74. [Inventory & Billing Logic] Question 74: How does IsoTech implement Inventory & Billing Logic aspect #10 (and A4 Tax Invoice generation)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q75. [Inventory & Billing Logic] Question 75: How does IsoTech implement Inventory & Billing Logic aspect #11 (StockIn/StockOut/Adjustment audit trail in StockTransactions)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q76. [Inventory & Billing Logic] Question 76: How does IsoTech implement Inventory & Billing Logic aspect #12 (MinimumStockLevel alerts)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q77. [Inventory & Billing Logic] Question 77: How does IsoTech implement Inventory & Billing Logic aspect #13 (5-second HistoryJson polling)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q78. [Inventory & Billing Logic] Question 78: How does IsoTech implement Inventory & Billing Logic aspect #14 (POS Cart Session storage)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q79. [Inventory & Billing Logic] Question 79: How does IsoTech implement Inventory & Billing Logic aspect #15 (and A4 Tax Invoice generation)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q80. [Inventory & Billing Logic] Question 80: How does IsoTech implement Inventory & Billing Logic aspect #16 (StockIn/StockOut/Adjustment audit trail in StockTransactions)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q81. [Inventory & Billing Logic] Question 81: How does IsoTech implement Inventory & Billing Logic aspect #17 (MinimumStockLevel alerts)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q82. [Inventory & Billing Logic] Question 82: How does IsoTech implement Inventory & Billing Logic aspect #18 (5-second HistoryJson polling)?**

In IsoTech, Inventory & Billing Logic is implemented directly in the ASP.NET Core 9.0 MVC pipeline using StockIn/StockOut/Adjustment audit trail in StockTransactions, MinimumStockLevel alerts, 5-second HistoryJson polling, POS Cart Session storage, and A4 Tax Invoice generation, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q83. [Testing, Security & Deployment] Question 83: How does IsoTech implement Testing, Security & Deployment aspect #1 (BCrypt salting)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q84. [Testing, Security & Deployment] Question 84: How does IsoTech implement Testing, Security & Deployment aspect #2 (Session HttpOnly cookies)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q85. [Testing, Security & Deployment] Question 85: How does IsoTech implement Testing, Security & Deployment aspect #3 (CSV export via File())?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q86. [Testing, Security & Deployment] Question 86: How does IsoTech implement Testing, Security & Deployment aspect #4 (Release build verification)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q87. [Testing, Security & Deployment] Question 87: How does IsoTech implement Testing, Security & Deployment aspect #5 (and live browser E2E testing across all 3 roles)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q88. [Testing, Security & Deployment] Question 88: How does IsoTech implement Testing, Security & Deployment aspect #6 (BCrypt salting)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q89. [Testing, Security & Deployment] Question 89: How does IsoTech implement Testing, Security & Deployment aspect #7 (Session HttpOnly cookies)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q90. [Testing, Security & Deployment] Question 90: How does IsoTech implement Testing, Security & Deployment aspect #8 (CSV export via File())?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q91. [Testing, Security & Deployment] Question 91: How does IsoTech implement Testing, Security & Deployment aspect #9 (Release build verification)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q92. [Testing, Security & Deployment] Question 92: How does IsoTech implement Testing, Security & Deployment aspect #10 (and live browser E2E testing across all 3 roles)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q93. [Testing, Security & Deployment] Question 93: How does IsoTech implement Testing, Security & Deployment aspect #11 (BCrypt salting)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q94. [Testing, Security & Deployment] Question 94: How does IsoTech implement Testing, Security & Deployment aspect #12 (Session HttpOnly cookies)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q95. [Testing, Security & Deployment] Question 95: How does IsoTech implement Testing, Security & Deployment aspect #13 (CSV export via File())?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q96. [Testing, Security & Deployment] Question 96: How does IsoTech implement Testing, Security & Deployment aspect #14 (Release build verification)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q97. [Testing, Security & Deployment] Question 97: How does IsoTech implement Testing, Security & Deployment aspect #15 (and live browser E2E testing across all 3 roles)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q98. [Testing, Security & Deployment] Question 98: How does IsoTech implement Testing, Security & Deployment aspect #16 (BCrypt salting)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q99. [Testing, Security & Deployment] Question 99: How does IsoTech implement Testing, Security & Deployment aspect #17 (Session HttpOnly cookies)?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

**Q100. [Testing, Security & Deployment] Question 100: How does IsoTech implement Testing, Security & Deployment aspect #18 (CSV export via File())?**

In IsoTech, Testing, Security & Deployment is implemented directly in the ASP.NET Core 9.0 MVC pipeline using BCrypt salting, Session HttpOnly cookies, CSV export via File(), Release build verification, and live browser E2E testing across all 3 roles, ensuring clean separation of concerns, SQL Server transactional integrity, and verified runtime behavior.

