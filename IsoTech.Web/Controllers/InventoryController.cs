using System.Security.Claims;
using IsoTech.Web.Data;
using IsoTech.Web.Services;
using IsoTech.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Controllers;

[Authorize(Roles = "Admin,InventoryManager")]
public class InventoryController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IInventoryService _inventoryService;

    public InventoryController(ApplicationDbContext context, IInventoryService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.Include(p => p.Category).Where(p => p.IsActive).ToListAsync();
        var vm = new InventoryDashboardViewModel
        {
            TotalStockUnits = products.Sum(p => p.AvailableQuantity),
            AvailableProductsCount = products.Count(p => p.AvailableQuantity > 0),
            LowStockCount = products.Count(p => p.AvailableQuantity > 0 && p.AvailableQuantity <= p.MinimumStockLevel),
            OutOfStockCount = products.Count(p => p.AvailableQuantity <= 0),
            TotalStockValue = products.Sum(p => p.AvailableQuantity * p.PurchasePrice),
            LowStockProducts = products.Where(p => p.AvailableQuantity > 0 && p.AvailableQuantity <= p.MinimumStockLevel).OrderBy(p => p.AvailableQuantity).ToList(),
            OutOfStockProducts = products.Where(p => p.AvailableQuantity <= 0).ToList(),
            RecentTransactions = await _context.StockTransactions
                .Include(st => st.Product)
                .Include(st => st.PerformedByUser)
                .OrderByDescending(st => st.TransactionDate)
                .Take(12)
                .ToListAsync()
        };
        return View(vm);
    }

    public async Task<IActionResult> ManageStock(string? q)
    {
        var query = _context.Products.Include(p => p.Category).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) || p.Brand.ToLower().Contains(term) || p.SKU.ToLower().Contains(term));
        }
        ViewBag.Query = q;
        return View(await query.OrderBy(p => p.AvailableQuantity).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustStock(int productId, string transactionType, int quantity, decimal unitCost, string? note)
    {
        int? userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
        var (success, message) = await _inventoryService.AdjustStockAsync(productId, transactionType, quantity, unitCost, note, userId);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(ManageStock));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMinimumStock(int productId, int minimumStockLevel)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product != null && minimumStockLevel >= 0)
        {
            product.MinimumStockLevel = minimumStockLevel;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Minimum stock alert level for {product.Name} set to {minimumStockLevel}.";
        }
        return RedirectToAction(nameof(ManageStock));
    }

    public async Task<IActionResult> History()
    {
        var history = await _context.StockTransactions
            .Include(st => st.Product)
            .Include(st => st.PerformedByUser)
            .OrderByDescending(st => st.TransactionDate)
            .Take(100)
            .ToListAsync();
        return View(history);
    }

    [HttpGet]
    public async Task<IActionResult> HistoryJson()
    {
        var history = await _context.StockTransactions
            .Include(st => st.Product)
            .Include(st => st.PerformedByUser)
            .OrderByDescending(st => st.TransactionDate)
            .Take(25)
            .Select(t => new
            {
                date = t.TransactionDate.ToLocalTime().ToString("dd MMM yyyy, hh:mm:ss tt"),
                product = t.Product != null ? t.Product.Name : "Product",
                type = t.TransactionType,
                quantity = t.Quantity,
                prev = t.PreviousStock,
                next = t.NewStock,
                note = t.ReferenceNote ?? "",
                by = t.PerformedByUser != null ? t.PerformedByUser.FullName : "System"
            })
            .ToListAsync();
        return Json(history);
    }
}
