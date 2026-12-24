using System.ComponentModel.DataAnnotations;
using IsoTech.Web.Models;

namespace IsoTech.Web.ViewModels;

public class HomeViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> LimitedTimeOffers { get; set; } = new();
    public List<Product> BestSellers { get; set; } = new();
    public List<Product> FeaturedSmartphones { get; set; } = new();
    public List<Product> SmartwatchesAndAudio { get; set; } = new();
    public List<Product> AccessoriesAndChargers { get; set; } = new();
    public HashSet<int> WishlistProductIds { get; set; } = new();
    public int CartCount { get; set; }
}

public class ShopFilterViewModel
{
    public string? Query { get; set; }
    public string? CategorySlug { get; set; }
    public string? Brand { get; set; }
    public bool DealsOnly { get; set; }
    public string? SortBy { get; set; }
    public List<Category> Categories { get; set; } = new();
    public List<string> Brands { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public HashSet<int> WishlistProductIds { get; set; } = new();
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Username or Email is required.")]
    [Display(Name = "Username or Email")]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full Name is required.")]
    [Display(Name = "Full Name")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(60)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, MinLength(6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, Compare("Password", ErrorMessage = "Passwords do not match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class CheckoutViewModel
{
    public List<CartItemViewModel> CartItems { get; set; } = new();
    public GSTSetting ActiveGST { get; set; } = new();

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    [Required, StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string City { get; set; } = "Pune";

    [Required, StringLength(60)]
    public string State { get; set; } = "Maharashtra";

    public bool IsInterState { get; set; }
    public string PaymentMethod { get; set; } = "UPI";
    public string? Notes { get; set; }
}

public class CartItemViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MaxStock { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class AdminDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalEmployees { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalSalesCount { get; set; }
    public decimal TodaySalesRevenue { get; set; }
    public decimal TotalRevenue { get; set; }
    public List<Sale> RecentTransactions { get; set; } = new();
    public List<Product> LowStockProducts { get; set; } = new();
}

public class InventoryDashboardViewModel
{
    public int TotalStockUnits { get; set; }
    public int AvailableProductsCount { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public decimal TotalStockValue { get; set; }
    public List<Product> LowStockProducts { get; set; } = new();
    public List<Product> OutOfStockProducts { get; set; } = new();
    public List<StockTransaction> RecentTransactions { get; set; } = new();
}

public class BillingPosViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();
    public GSTSetting ActiveGST { get; set; } = new();
    public List<CartItemViewModel> CartItems { get; set; } = new();
    public int? SelectedCustomerId { get; set; }
    public decimal DiscountAmount { get; set; }
    public bool IsInterState { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string? Notes { get; set; }
    public List<Sale> RecentSales { get; set; } = new();
}

public class SalesReportViewModel
{
    public string Period { get; set; } = "Monthly";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? SearchQuery { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalSubtotal { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalCGST { get; set; }
    public decimal TotalSGST { get; set; }
    public decimal TotalIGST { get; set; }
    public decimal TotalGST { get; set; }
    public decimal TotalRevenue { get; set; }
    public List<Sale> Transactions { get; set; } = new();
    public List<ProductSalesSummary> ProductWiseSales { get; set; } = new();
}

public class ProductSalesSummary
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
}
