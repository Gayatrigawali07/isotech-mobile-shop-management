using IsoTech.Web.Data;
using IsoTech.Web.Helpers;
using IsoTech.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Take(5)
            .ToListAsync();

        var allProducts = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderBy(p => p.ProductId)
            .ToListAsync();

        var wishlistKey = HttpContext.Session.GetOrCreateWishlistKey();
        var wishlistIds = await _context.WishlistItems
            .Where(w => w.SessionKey == wishlistKey)
            .Select(w => w.ProductId)
            .ToListAsync();

        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("IsoTechCart") ?? new();

        var vm = new HomeViewModel
        {
            Categories = categories,
            LimitedTimeOffers = allProducts
                .Where(p => p.SKU == "ISO-ACC-65W" || p.SKU == "ISO-APL-APP2" || p.SKU == "ISO-SAM-S24U")
                .OrderByDescending(p => p.DiscountPercentage)
                .ThenBy(p => p.SKU == "ISO-APL-APP2" ? 0 : 1)
                .ToList(),
            BestSellers = allProducts.Where(p => p.SectionTag == "BestSeller").Take(8).ToList(),
            FeaturedSmartphones = allProducts.Where(p => p.SectionTag == "FeaturedSmartphone").Take(4).ToList(),
            SmartwatchesAndAudio = allProducts.Where(p => p.SectionTag == "SmartwatchAudio").Take(4).ToList(),
            AccessoriesAndChargers = allProducts.Where(p => p.SectionTag == "AccessoryCharger").Take(4).ToList(),
            WishlistProductIds = wishlistIds.ToHashSet(),
            CartCount = cart.Sum(c => c.Quantity)
        };

        return View(vm);
    }

    public IActionResult About() => View();

    [HttpGet]
    public IActionResult Contact() => View(new IsoTech.Web.Models.ContactMessage());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(IsoTech.Web.Models.ContactMessage model)
    {
        if (!ModelState.IsValid)
            return View(model);

        model.FullName = model.FullName.Trim();
        model.Email = model.Email.Trim();
        model.Message = model.Message.Trim();
        model.CreatedAt = DateTime.UtcNow;

        _context.ContactMessages.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Thank you! Your inquiry has been saved and IsoTech support will contact you shortly.";
        return RedirectToAction(nameof(Contact));
    }

    public IActionResult Help() => View();

    [HttpGet]
    public async Task<IActionResult> TrackOrder(string? invoiceNumber)
    {
        ViewBag.InvoiceNumber = invoiceNumber;
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            return View();

        var invoice = await _context.Invoices
            .Include(i => i.Sale)
                .ThenInclude(s => s!.SaleDetails)
                    .ThenInclude(sd => sd.Product)
            .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber.Trim());

        return View(invoice);
    }

    public IActionResult Error() => View();
}
