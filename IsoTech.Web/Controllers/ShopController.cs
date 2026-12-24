using IsoTech.Web.Data;
using IsoTech.Web.Helpers;
using IsoTech.Web.Models;
using IsoTech.Web.Services;
using IsoTech.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Controllers;

public class ShopController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IBillingService _billingService;

    public ShopController(ApplicationDbContext context, IBillingService billingService)
    {
        _context = context;
        _billingService = billingService;
    }

    public async Task<IActionResult> Categories()
    {
        var categories = await _context.Categories
            .Include(c => c.Products)
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
        return View(categories);
    }

    public async Task<IActionResult> Index(string? q, string? category, string? brand, bool deals = false, string? sort = null)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(q))
        {
            string term = q.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Brand.ToLower().Contains(term) ||
                p.Model.ToLower().Contains(term) ||
                p.ShortDescription.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category != null && p.Category.Slug == category);
        }

        if (!string.IsNullOrWhiteSpace(brand))
        {
            query = query.Where(p => p.Brand.ToLower() == brand.Trim().ToLower());
        }

        if (deals)
        {
            query = query.Where(p => p.OriginalPrice > p.SellingPrice);
        }

        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.SellingPrice),
            "price_desc" => query.OrderByDescending(p => p.SellingPrice),
            "discount" => query.OrderByDescending(p => p.OriginalPrice - p.SellingPrice),
            _ => query.OrderBy(p => p.ProductId)
        };

        var wishlistKey = HttpContext.Session.GetOrCreateWishlistKey();
        var wishlistIds = await _context.WishlistItems
            .Where(w => w.SessionKey == wishlistKey)
            .Select(w => w.ProductId)
            .ToListAsync();

        var vm = new ShopFilterViewModel
        {
            Query = q,
            CategorySlug = category,
            Brand = brand,
            DealsOnly = deals,
            SortBy = sort,
            Categories = await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync(),
            Brands = await _context.Products.Where(p => p.IsActive).Select(p => p.Brand).Distinct().OrderBy(b => b).ToListAsync(),
            Products = await query.ToListAsync(),
            WishlistProductIds = wishlistIds.ToHashSet()
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.ProductId == id && p.IsActive);

        if (product == null) return NotFound();

        ViewBag.RelatedProducts = await _context.Products
            .Where(p => p.IsActive && p.CategoryId == product.CategoryId && p.ProductId != id)
            .Take(4)
            .ToListAsync();

        return View(product);
    }

    [HttpGet]
    public async Task<IActionResult> QuickViewJson(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id && p.IsActive);

        if (product == null) return NotFound();

        return Json(new
        {
            product.ProductId,
            product.Name,
            product.Brand,
            product.Model,
            product.SKU,
            Category = product.Category?.Name ?? "Electronics",
            product.ShortDescription,
            product.Description,
            product.ImageUrl,
            product.SellingPrice,
            product.OriginalPrice,
            product.DiscountPercentage,
            product.AvailableQuantity
        });
    }

    [HttpGet]
    public IActionResult Cart()
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("IsoTechCart") ?? new();
        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, bool ajax = false, bool buyNow = false)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);
        if (product == null)
            return ajax ? Json(new { success = false, message = "Product not found." }) : NotFound();

        if (product.AvailableQuantity <= 0)
            return ajax ? Json(new { success = false, message = "Out of stock." }) : RedirectToAction("Details", new { id = productId });

        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("IsoTechCart") ?? new();
        var existing = cart.FirstOrDefault(c => c.ProductId == productId);
        if (existing != null)
        {
            existing.Quantity = Math.Min(existing.Quantity + quantity, product.AvailableQuantity);
            existing.MaxStock = product.AvailableQuantity;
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

        HttpContext.Session.SetObjectAsJson("IsoTechCart", cart);
        int totalCount = cart.Sum(c => c.Quantity);

        if (ajax)
            return Json(new { success = true, cartCount = totalCount, message = $"{product.Name} added to cart." });

        if (buyNow)
            return RedirectToAction("Checkout");

        TempData["Success"] = $"{product.Name} added to cart.";
        return RedirectToAction("Cart");
    }

    [HttpPost]
    public IActionResult UpdateCart(int productId, int quantity)
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("IsoTechCart") ?? new();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);
        if (item != null)
        {
            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = Math.Min(quantity, item.MaxStock);
            HttpContext.Session.SetObjectAsJson("IsoTechCart", cart);
        }
        return RedirectToAction("Cart");
    }

    [HttpPost]
    public IActionResult RemoveFromCart(int productId)
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("IsoTechCart") ?? new();
        cart.RemoveAll(c => c.ProductId == productId);
        HttpContext.Session.SetObjectAsJson("IsoTechCart", cart);
        return RedirectToAction("Cart");
    }

    [HttpGet]
    public async Task<IActionResult> Wishlist()
    {
        var key = HttpContext.Session.GetOrCreateWishlistKey();
        var items = await _context.WishlistItems
            .Include(w => w.Product)
            .Where(w => w.SessionKey == key && w.Product != null && w.Product.IsActive)
            .Select(w => w.Product!)
            .ToListAsync();
        return View(items);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleWishlist(int productId)
    {
        var key = HttpContext.Session.GetOrCreateWishlistKey();
        var existing = await _context.WishlistItems
            .FirstOrDefaultAsync(w => w.SessionKey == key && w.ProductId == productId);

        bool added;
        if (existing != null)
        {
            _context.WishlistItems.Remove(existing);
            added = false;
        }
        else
        {
            _context.WishlistItems.Add(new WishlistItem
            {
                SessionKey = key,
                ProductId = productId,
                CreatedAt = DateTime.UtcNow
            });
            added = true;
        }
        await _context.SaveChangesAsync();
        int count = await _context.WishlistItems.CountAsync(w => w.SessionKey == key);
        return Json(new { success = true, added, wishlistCount = count });
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("IsoTechCart") ?? new();
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty. Add products before checking out.";
            return RedirectToAction(nameof(Cart));
        }
        var vm = new CheckoutViewModel
        {
            CartItems = cart,
            ActiveGST = await _billingService.GetActiveGSTSettingAsync(),
            FullName = User.Identity?.IsAuthenticated == true ? (User.Identity.Name ?? "") : ""
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItemViewModel>>("IsoTechCart") ?? new();
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Cart));
        }

        if (!ModelState.IsValid)
        {
            model.CartItems = cart;
            model.ActiveGST = await _billingService.GetActiveGSTSettingAsync();
            return View(model);
        }

        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Phone == model.Phone.Trim());
        if (customer == null)
        {
            customer = new Customer
            {
                FullName = model.FullName.Trim(),
                Phone = model.Phone.Trim(),
                Email = model.Email?.Trim(),
                Address = model.Address.Trim(),
                City = model.City.Trim(),
                State = model.State.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }

        var (success, message, invoice) = await _billingService.CreateSaleAndInvoiceAsync(
            customer.CustomerId,
            cart,
            0m,
            model.IsInterState,
            model.PaymentMethod,
            model.Notes ?? "Online Storefront Checkout",
            null);

        if (!success || invoice == null)
        {
            TempData["Error"] = message;
            model.CartItems = cart;
            model.ActiveGST = await _billingService.GetActiveGSTSettingAsync();
            return View(model);
        }

        HttpContext.Session.Remove("IsoTechCart");
        TempData["Success"] = $"Order placed successfully! Your Invoice Number is {invoice.InvoiceNumber}.";
        return RedirectToAction("TrackOrder", "Home", new { invoiceNumber = invoice.InvoiceNumber });
    }
}
