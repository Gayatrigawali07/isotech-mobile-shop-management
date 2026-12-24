using IsoTech.Web.Data;
using IsoTech.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Services;

public interface IReportService
{
    Task<SalesReportViewModel> GetSalesReportAsync(string period, DateTime? startDate, DateTime? endDate, string? search);
}

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SalesReportViewModel> GetSalesReportAsync(string period, DateTime? startDate, DateTime? endDate, string? search)
    {
        var now = DateTime.UtcNow;
        DateTime start = startDate ?? period switch
        {
            "Daily" => now.Date,
            "Weekly" => now.Date.AddDays(-7),
            "Yearly" => new DateTime(now.Year, 1, 1),
            _ => new DateTime(now.Year, now.Month, 1) // Monthly default
        };
        DateTime end = (endDate ?? now.Date).Date.AddDays(1).AddTicks(-1);

        var query = _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.Invoice)
            .Include(s => s.SaleDetails)
                .ThenInclude(sd => sd.Product)
            .Where(s => s.SaleDate >= start && s.SaleDate <= end);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string q = search.Trim().ToLower();
            query = query.Where(s =>
                s.SaleNumber.ToLower().Contains(q) ||
                (s.Invoice != null && s.Invoice.InvoiceNumber.ToLower().Contains(q)) ||
                (s.Customer != null && s.Customer.FullName.ToLower().Contains(q)));
        }

        var sales = await query.OrderByDescending(s => s.SaleDate).ToListAsync();

        var productSummary = sales
            .SelectMany(s => s.SaleDetails)
            .Where(sd => sd.Product != null)
            .GroupBy(sd => new { sd.ProductId, sd.Product!.Name, sd.Product.Brand })
            .Select(g => new ProductSalesSummary
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                Brand = g.Key.Brand,
                UnitsSold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.LineTotal)
            })
            .OrderByDescending(x => x.Revenue)
            .ToList();

        return new SalesReportViewModel
        {
            Period = period,
            StartDate = start.Date,
            EndDate = end.Date,
            SearchQuery = search,
            TotalOrders = sales.Count,
            TotalSubtotal = sales.Sum(s => s.Subtotal),
            TotalDiscount = sales.Sum(s => s.DiscountAmount),
            TotalCGST = sales.Sum(s => s.CGSTAmount),
            TotalSGST = sales.Sum(s => s.SGSTAmount),
            TotalIGST = sales.Sum(s => s.IGSTAmount),
            TotalGST = sales.Sum(s => s.TotalGSTAmount),
            TotalRevenue = sales.Sum(s => s.GrandTotal),
            Transactions = sales,
            ProductWiseSales = productSummary
        };
    }
}
