using IsoTech.Web.Data;
using IsoTech.Web.Models;
using IsoTech.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Services;

public interface IBillingService
{
    Task<GSTSetting> GetActiveGSTSettingAsync();
    Task<(bool Success, string Message, Invoice? Invoice)> CreateSaleAndInvoiceAsync(
        int customerId,
        List<CartItemViewModel> items,
        decimal discountAmount,
        bool isInterState,
        string paymentMethod,
        string? notes,
        int? billedByUserId);
}

public class BillingService : IBillingService
{
    private readonly ApplicationDbContext _context;

    public BillingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GSTSetting> GetActiveGSTSettingAsync()
    {
        var setting = await _context.GSTSettings
            .Where(g => g.IsActive)
            .OrderByDescending(g => g.UpdatedAt)
            .FirstOrDefaultAsync();

        if (setting == null)
        {
            setting = new GSTSetting
            {
                SettingName = "Default Electronics GST",
                CGSTRate = 9.00m,
                SGSTRate = 9.00m,
                IGSTRate = 18.00m,
                IsActive = true,
                UpdatedAt = DateTime.UtcNow
            };
            _context.GSTSettings.Add(setting);
            await _context.SaveChangesAsync();
        }
        return setting;
    }

    public async Task<(bool Success, string Message, Invoice? Invoice)> CreateSaleAndInvoiceAsync(
        int customerId,
        List<CartItemViewModel> items,
        decimal discountAmount,
        bool isInterState,
        string paymentMethod,
        string? notes,
        int? billedByUserId)
    {
        if (items == null || items.Count == 0)
            return (false, "Cart is empty. Add at least one product.", null);

        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == customerId);
        if (customer == null)
            return (false, "Selected customer was not found.", null);

        var gst = await GetActiveGSTSettingAsync();

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            decimal subtotal = 0m;
            var saleDetails = new List<SaleDetail>();

            foreach (var item in items)
            {
                if (item.Quantity <= 0)
                    return (false, $"Invalid quantity for {item.ProductName}.", null);

                var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == item.ProductId);
                if (product == null || !product.IsActive)
                    return (false, $"Product {item.ProductName} is no longer available.", null);

                if (product.AvailableQuantity < item.Quantity)
                    return (false, $"Insufficient stock for {product.Name}. Available: {product.AvailableQuantity}, Requested: {item.Quantity}.", null);

                int prevStock = product.AvailableQuantity;
                product.AvailableQuantity -= item.Quantity;

                decimal lineTotal = product.SellingPrice * item.Quantity;
                subtotal += lineTotal;

                saleDetails.Add(new SaleDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.SellingPrice,
                    LineTotal = lineTotal
                });

                _context.StockTransactions.Add(new StockTransaction
                {
                    ProductId = product.ProductId,
                    TransactionType = "Sale",
                    Quantity = item.Quantity,
                    PreviousStock = prevStock,
                    NewStock = product.AvailableQuantity,
                    UnitCost = product.PurchasePrice,
                    ReferenceNote = $"Sold to {customer.FullName}",
                    PerformedByUserId = billedByUserId,
                    TransactionDate = DateTime.UtcNow
                });
            }

            if (discountAmount < 0) discountAmount = 0;
            if (discountAmount > subtotal) discountAmount = subtotal;

            decimal taxableAmount = subtotal - discountAmount;
            decimal cgstAmount = 0m;
            decimal sgstAmount = 0m;
            decimal igstAmount = 0m;

            if (isInterState)
            {
                igstAmount = Math.Round(taxableAmount * (gst.IGSTRate / 100m), 2);
            }
            else
            {
                cgstAmount = Math.Round(taxableAmount * (gst.CGSTRate / 100m), 2);
                sgstAmount = Math.Round(taxableAmount * (gst.SGSTRate / 100m), 2);
            }

            decimal totalGst = cgstAmount + sgstAmount + igstAmount;
            decimal grandTotal = taxableAmount + totalGst;

            // Generate unique SaleNumber and InvoiceNumber with duplicate prevention
            string dateToken = DateTime.UtcNow.ToString("yyyyMMdd");
            string randomToken = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            string saleNumber = $"SAL-{dateToken}-{randomToken}";
            string invoiceNumber = $"INV-ISO-{dateToken}-{randomToken}";

            while (await _context.Invoices.AnyAsync(i => i.InvoiceNumber == invoiceNumber))
            {
                randomToken = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
                saleNumber = $"SAL-{dateToken}-{randomToken}";
                invoiceNumber = $"INV-ISO-{dateToken}-{randomToken}";
            }

            var sale = new Sale
            {
                SaleNumber = saleNumber,
                CustomerId = customer.CustomerId,
                BilledByUserId = billedByUserId,
                SaleDate = DateTime.UtcNow,
                Subtotal = subtotal,
                DiscountAmount = discountAmount,
                CGSTAmount = cgstAmount,
                SGSTAmount = sgstAmount,
                IGSTAmount = igstAmount,
                TotalGSTAmount = totalGst,
                GrandTotal = grandTotal,
                PaymentMethod = string.IsNullOrWhiteSpace(paymentMethod) ? "Cash" : paymentMethod,
                PaymentStatus = "Paid",
                IsInterState = isInterState,
                Notes = notes,
                SaleDetails = saleDetails
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            var invoice = new Invoice
            {
                InvoiceNumber = invoiceNumber,
                SaleId = sale.SaleId,
                IssuedDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow,
                Status = "Paid",
                CustomerName = customer.FullName,
                CustomerPhone = customer.Phone,
                BillingAddress = customer.Address ?? $"{customer.City}, {customer.State}",
                Notes = notes
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return (true, $"Invoice {invoiceNumber} generated successfully.", invoice);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, $"Billing error: {ex.Message}", null);
        }
    }
}
