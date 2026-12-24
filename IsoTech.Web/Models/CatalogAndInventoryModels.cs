using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IsoTech.Web.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Supplier
{
    public int SupplierId { get; set; }

    [Required, StringLength(120)]
    public string CompanyName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ContactPerson { get; set; }

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(30)]
    public string? GSTNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Product
{
    public int ProductId { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Brand { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string SKU { get; set; } = string.Empty;

    [StringLength(300)]
    public string ShortDescription { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PurchasePrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal OriginalPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SellingPrice { get; set; }

    public int AvailableQuantity { get; set; }

    public int MinimumStockLevel { get; set; } = 5;

    [StringLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(50)]
    public string SectionTag { get; set; } = "General";

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public int DiscountPercentage =>
        OriginalPrice > SellingPrice && OriginalPrice > 0
            ? (int)Math.Round(((OriginalPrice - SellingPrice) / OriginalPrice) * 100)
            : 0;

    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
}

public class StockTransaction
{
    public int StockTransactionId { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required, StringLength(30)]
    public string TransactionType { get; set; } = "StockIn"; // StockIn, StockOut, Sale, Adjustment

    public int Quantity { get; set; }

    public int PreviousStock { get; set; }

    public int NewStock { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitCost { get; set; }

    [StringLength(250)]
    public string? ReferenceNote { get; set; }

    public int? PerformedByUserId { get; set; }
    public User? PerformedByUser { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
}
