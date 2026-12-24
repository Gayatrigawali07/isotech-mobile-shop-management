using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IsoTech.Web.Models;

public class Customer
{
    public int CustomerId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(60)]
    public string? City { get; set; }

    [StringLength(60)]
    public string? State { get; set; } = "Maharashtra";

    [StringLength(20)]
    public string? GSTIN { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}

public class GSTSetting
{
    public int GSTSettingId { get; set; }

    [Required, StringLength(80)]
    public string SettingName { get; set; } = "Standard Electronics GST";

    [Column(TypeName = "decimal(5,2)")]
    public decimal CGSTRate { get; set; } = 9.00m;

    [Column(TypeName = "decimal(5,2)")]
    public decimal SGSTRate { get; set; } = 9.00m;

    [Column(TypeName = "decimal(5,2)")]
    public decimal IGSTRate { get; set; } = 18.00m;

    public bool IsActive { get; set; } = true;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Sale
{
    public int SaleId { get; set; }

    [Required, StringLength(40)]
    public string SaleNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public int? BilledByUserId { get; set; }
    public User? BilledByUser { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CGSTAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SGSTAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal IGSTAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalGSTAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal GrandTotal { get; set; }

    [Required, StringLength(30)]
    public string PaymentMethod { get; set; } = "Cash";

    [Required, StringLength(30)]
    public string PaymentStatus { get; set; } = "Paid";

    public bool IsInterState { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
    public Invoice? Invoice { get; set; }
}

public class SaleDetail
{
    public int SaleDetailId { get; set; }

    public int SaleId { get; set; }
    public Sale? Sale { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }
}

public class Invoice
{
    public int InvoiceId { get; set; }

    [Required, StringLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public int SaleId { get; set; }
    public Sale? Sale { get; set; }

    public DateTime IssuedDate { get; set; } = DateTime.UtcNow;

    public DateTime? DueDate { get; set; }

    [Required, StringLength(30)]
    public string Status { get; set; } = "Paid";

    [Required, StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string CustomerPhone { get; set; } = string.Empty;

    [StringLength(250)]
    public string? BillingAddress { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }
}

public class WishlistItem
{
    public int WishlistItemId { get; set; }

    [Required, StringLength(100)]
    public string SessionKey { get; set; } = string.Empty;

    public int? UserId { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class ContactMessage
{
    public int ContactMessageId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
