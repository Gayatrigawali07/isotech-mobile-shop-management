using System.Security.Claims;
using IsoTech.Web.Data;
using IsoTech.Web.Helpers;
using IsoTech.Web.Models;
using IsoTech.Web.Services;
using IsoTech.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Controllers;

[Authorize(Roles = "Admin,BillingStaff")]
public class BillingController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IBillingService _billingService;

    public BillingController(ApplicationDbContext context, IBillingService billingService)
    {
        _context = context;
        _billingService = billingService;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _context.Products.Include(p => p.Category).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) || p.Brand.ToLower().Contains(term) || p.SKU.ToLower().Contains(term));
        }

        var posCart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("PosCart") ?? new();
        var vm = new BillingPosViewModel
        {
            Products = await query.OrderBy(p => p.Name).ToListAsync(),
            Customers = await _context.Customers.OrderBy(c => c.FullName).ToListAsync(),
            ActiveGST = await _billingService.GetActiveGSTSettingAsync(),
            CartItems = posCart,
            RecentSales = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.Invoice)
                .OrderByDescending(s => s.SaleDate)
                .Take(6)
                .ToListAsync()
        };
        ViewBag.Query = q;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToPosCart(int productId, int quantity = 1)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);
        if (product == null || product.AvailableQuantity <= 0)
        {
            TempData["Error"] = "Product is out of stock or unavailable.";
            return RedirectToAction(nameof(Index));
        }

        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("PosCart") ?? new();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);
        if (item != null)
        {
            item.Quantity = Math.Min(item.Quantity + quantity, product.AvailableQuantity);
            item.MaxStock = product.AvailableQuantity;
        }
        else
        {
            cart.Add(new CartItemViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.Name,
                Brand = product.Brand,
                ImageUrl = product.ImageUrl,
                UnitPrice = product.SellingPrice,
                Quantity = Math.Min(quantity, product.AvailableQuantity),
                MaxStock = product.AvailableQuantity
            });
        }

        HttpContext.Session.SetObjectAsJson("PosCart", cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromPosCart(int productId)
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("PosCart") ?? new();
        cart.RemoveAll(c => c.ProductId == productId);
        HttpContext.Session.SetObjectAsJson("PosCart", cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateInvoice(int customerId, decimal discountAmount, bool isInterState, string paymentMethod, string? notes)
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("PosCart") ?? new();
        int? userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        var (success, message, invoice) = await _billingService.CreateSaleAndInvoiceAsync(
            customerId, cart, discountAmount, isInterState, paymentMethod, notes, userId);

        if (!success || invoice == null)
        {
            TempData["Error"] = message;
            return RedirectToAction(nameof(Index));
        }

        HttpContext.Session.Remove("PosCart");
        TempData["Success"] = message;
        return RedirectToAction(nameof(Invoice), new { id = invoice.InvoiceId });
    }

    public async Task<IActionResult> Invoice(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Sale)
                .ThenInclude(s => s!.Customer)
            .Include(i => i.Sale)
                .ThenInclude(s => s!.BilledByUser)
            .Include(i => i.Sale)
                .ThenInclude(s => s!.SaleDetails)
                    .ThenInclude(sd => sd.Product)
            .FirstOrDefaultAsync(i => i.InvoiceId == id);

        if (invoice == null) return NotFound();
        ViewBag.GST = await _billingService.GetActiveGSTSettingAsync();
        return View(invoice);
    }

    // ==================== CUSTOMERS CRUD & HISTORY ====================
    public async Task<IActionResult> Customers()
    {
        var customers = await _context.Customers
            .Include(c => c.Sales)
            .OrderByDescending(c => c.CustomerId)
            .ToListAsync();
        return View(customers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCustomer(Customer customer, string? returnTo)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please provide valid customer name and phone.";
            return RedirectToAction(returnTo == "Index" ? nameof(Index) : nameof(Customers));
        }
        customer.CreatedAt = DateTime.UtcNow;
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Customer '{customer.FullName}' added.";
        return RedirectToAction(returnTo == "Index" ? nameof(Index) : nameof(Customers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCustomer(Customer customer)
    {
        var existing = await _context.Customers.FindAsync(customer.CustomerId);
        if (existing != null)
        {
            existing.FullName = customer.FullName;
            existing.Phone = customer.Phone;
            existing.Email = customer.Email;
            existing.Address = customer.Address;
            existing.City = customer.City;
            existing.State = customer.State;
            existing.GSTIN = customer.GSTIN;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Customer '{existing.FullName}' updated.";
        }
        return RedirectToAction(nameof(Customers));
    }

    public async Task<IActionResult> CustomerHistory(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Sales)
                .ThenInclude(s => s.Invoice)
            .Include(c => c.Sales)
                .ThenInclude(s => s.SaleDetails)
                    .ThenInclude(sd => sd.Product)
            .FirstOrDefaultAsync(c => c.CustomerId == id);
        if (customer == null) return NotFound();
        return View(customer);
    }
}
