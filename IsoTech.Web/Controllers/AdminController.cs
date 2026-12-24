using IsoTech.Web.Data;
using IsoTech.Web.Models;
using IsoTech.Web.Services;
using IsoTech.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IReportService _reportService;
    private readonly IWebHostEnvironment _env;

    public AdminController(ApplicationDbContext context, IReportService reportService, IWebHostEnvironment env)
    {
        _context = context;
        _reportService = reportService;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.UtcNow.Date;
        var vm = new AdminDashboardViewModel
        {
            TotalProducts = await _context.Products.CountAsync(p => p.IsActive),
            TotalEmployees = await _context.Employees.CountAsync(e => e.IsActive),
            TotalCustomers = await _context.Customers.CountAsync(),
            TotalSalesCount = await _context.Sales.CountAsync(),
            TodaySalesRevenue = await _context.Sales
                .Where(s => s.SaleDate >= today)
                .SumAsync(s => (decimal?)s.GrandTotal) ?? 0m,
            TotalRevenue = await _context.Sales
                .SumAsync(s => (decimal?)s.GrandTotal) ?? 0m,
            RecentTransactions = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.Invoice)
                .OrderByDescending(s => s.SaleDate)
                .Take(8)
                .ToListAsync(),
            LowStockProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.AvailableQuantity <= p.MinimumStockLevel)
                .OrderBy(p => p.AvailableQuantity)
                .Take(8)
                .ToListAsync()
        };
        return View(vm);
    }

    // ==================== PRODUCTS CRUD ====================
    public async Task<IActionResult> Products(string? q)
    {
        var query = _context.Products.Include(p => p.Category).Include(p => p.Supplier).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) || p.Brand.ToLower().Contains(term) || p.SKU.ToLower().Contains(term));
        }
        ViewBag.Query = q;
        return View(await query.OrderByDescending(p => p.ProductId).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> CreateProduct()
    {
        ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Suppliers = await _context.Suppliers.Where(s => s.IsActive).ToListAsync();
        return View(new Product { MinimumStockLevel = 5, IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(Product product, IFormFile? imageFile)
    {
        if (await _context.Products.AnyAsync(p => p.SKU == product.SKU))
            ModelState.AddModelError("SKU", "SKU already exists.");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            ViewBag.Suppliers = await _context.Suppliers.Where(s => s.IsActive).ToListAsync();
            return View(product);
        }

        if (imageFile != null && imageFile.Length > 0)
            product.ImageUrl = await SaveProductImageAsync(imageFile);

        product.CreatedAt = DateTime.UtcNow;
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Product '{product.Name}' created successfully.";
        return RedirectToAction(nameof(Products));
    }

    [HttpGet]
    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();
        ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Suppliers = await _context.Suppliers.Where(s => s.IsActive).ToListAsync();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(Product product, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            ViewBag.Suppliers = await _context.Suppliers.Where(s => s.IsActive).ToListAsync();
            return View(product);
        }

        var existing = await _context.Products.FindAsync(product.ProductId);
        if (existing == null) return NotFound();

        existing.Name = product.Name;
        existing.Brand = product.Brand;
        existing.Model = product.Model;
        existing.SKU = product.SKU;
        existing.ShortDescription = product.ShortDescription;
        existing.Description = product.Description;
        existing.CategoryId = product.CategoryId;
        existing.SupplierId = product.SupplierId;
        existing.PurchasePrice = product.PurchasePrice;
        existing.OriginalPrice = product.OriginalPrice;
        existing.SellingPrice = product.SellingPrice;
        existing.AvailableQuantity = product.AvailableQuantity;
        existing.MinimumStockLevel = product.MinimumStockLevel;
        existing.SectionTag = product.SectionTag;
        existing.IsFeatured = product.IsFeatured;
        existing.IsActive = product.IsActive;

        if (imageFile != null && imageFile.Length > 0)
            existing.ImageUrl = await SaveProductImageAsync(imageFile);
        else if (!string.IsNullOrWhiteSpace(product.ImageUrl))
            existing.ImageUrl = product.ImageUrl;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Product '{existing.Name}' updated.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            bool hasSales = await _context.SaleDetails.AnyAsync(sd => sd.ProductId == id);
            if (hasSales)
            {
                product.IsActive = false;
                TempData["Success"] = $"Product '{product.Name}' deactivated (has historical sales).";
            }
            else
            {
                _context.Products.Remove(product);
                TempData["Success"] = $"Product '{product.Name}' deleted.";
            }
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Products));
    }

    private async Task<string> SaveProductImageAsync(IFormFile file)
    {
        var dir = Path.Combine(_env.WebRootPath, "images", "products");
        Directory.CreateDirectory(dir);
        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(dir, fileName);
        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);
        return $"/images/products/{fileName}";
    }

    // ==================== EMPLOYEES CRUD ====================
    public async Task<IActionResult> Employees()
    {
        var list = await _context.Employees
            .Include(e => e.User)
                .ThenInclude(u => u!.Role)
            .OrderBy(e => e.EmployeeId)
            .ToListAsync();
        ViewBag.Roles = await _context.Roles.ToListAsync();
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEmployee(Employee employee, string username, string password, int roleId)
    {
        if (await _context.Users.AnyAsync(u => u.Username == username || u.Email == employee.Email))
        {
            TempData["Error"] = "Username or Email already exists.";
            return RedirectToAction(nameof(Employees));
        }

        var user = new User
        {
            Username = username.Trim(),
            Email = employee.Email.Trim(),
            FullName = employee.FullName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(string.IsNullOrWhiteSpace(password) ? "Staff@123" : password),
            RoleId = roleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        employee.UserId = user.UserId;
        employee.EmployeeCode = string.IsNullOrWhiteSpace(employee.EmployeeCode)
            ? $"ISO-EMP-{DateTime.UtcNow:HHmmss}"
            : employee.EmployeeCode;
        employee.IsActive = true;
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Employee '{employee.FullName}' added with login '{user.Username}'.";
        return RedirectToAction(nameof(Employees));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateEmployeeRoleAndStatus(int employeeId, int roleId, bool isActive, decimal salary, string designation)
    {
        var emp = await _context.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        if (emp != null)
        {
            emp.IsActive = isActive;
            emp.Salary = salary;
            emp.Designation = designation;
            if (emp.User != null)
            {
                emp.User.RoleId = roleId;
                emp.User.IsActive = isActive;
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Updated employee '{emp.FullName}'.";
        }
        return RedirectToAction(nameof(Employees));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEmployee(int employeeId)
    {
        var emp = await _context.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        if (emp != null)
        {
            if (emp.User != null) _context.Users.Remove(emp.User);
            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Employee '{emp.FullName}' removed.";
        }
        return RedirectToAction(nameof(Employees));
    }

    // ==================== CATEGORIES & GST SETTINGS ====================
    public async Task<IActionResult> Categories()
    {
        return View(await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Slug))
            category.Slug = category.Name.ToLower().Replace(" ", "-").Replace("&", "and");
        category.IsActive = true;
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Category '{category.Name}' created.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpGet]
    public async Task<IActionResult> GSTSettings()
    {
        var setting = await _context.GSTSettings.OrderByDescending(g => g.UpdatedAt).FirstOrDefaultAsync()
            ?? new GSTSetting();
        return View(setting);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GSTSettings(GSTSetting model)
    {
        var existing = await _context.GSTSettings.FirstOrDefaultAsync(g => g.IsActive);
        if (existing != null)
        {
            existing.SettingName = model.SettingName;
            existing.CGSTRate = model.CGSTRate;
            existing.SGSTRate = model.SGSTRate;
            existing.IGSTRate = model.IGSTRate;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            model.IsActive = true;
            model.UpdatedAt = DateTime.UtcNow;
            _context.GSTSettings.Add(model);
        }
        await _context.SaveChangesAsync();
        TempData["Success"] = "GST rates updated successfully.";
        return RedirectToAction(nameof(GSTSettings));
    }

    // ==================== SALES REPORTS ====================
    public async Task<IActionResult> Reports(string period = "Monthly", DateTime? startDate = null, DateTime? endDate = null, string? search = null)
    {
        var vm = await _reportService.GetSalesReportAsync(period, startDate, endDate, search);
        return View(vm);
    }
}
