using IsoTech.Web.Data;
using IsoTech.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Services;

public interface IInventoryService
{
    Task<(bool Success, string Message)> AdjustStockAsync(int productId, string transactionType, int quantity, decimal unitCost, string? note, int? userId);
}

public class InventoryService : IInventoryService
{
    private readonly ApplicationDbContext _context;

    public InventoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message)> AdjustStockAsync(
        int productId, string transactionType, int quantity, decimal unitCost, string? note, int? userId)
    {
        if (quantity <= 0)
            return (false, "Quantity must be greater than zero.");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
            if (product == null)
                return (false, "Product not found.");

            int prevStock = product.AvailableQuantity;
            int newStock = prevStock;

            if (transactionType == "StockIn")
            {
                newStock = prevStock + quantity;
            }
            else if (transactionType == "StockOut")
            {
                if (prevStock < quantity)
                    return (false, $"Insufficient stock for {product.Name}. Available: {prevStock}.");
                newStock = prevStock - quantity;
            }
            else if (transactionType == "Adjustment")
            {
                newStock = quantity;
            }
            else
            {
                return (false, "Invalid transaction type.");
            }

            product.AvailableQuantity = newStock;
            if (unitCost > 0)
            {
                product.PurchasePrice = unitCost;
            }

            _context.StockTransactions.Add(new StockTransaction
            {
                ProductId = product.ProductId,
                TransactionType = transactionType,
                Quantity = quantity,
                PreviousStock = prevStock,
                NewStock = newStock,
                UnitCost = unitCost > 0 ? unitCost : product.PurchasePrice,
                ReferenceNote = note,
                PerformedByUserId = userId,
                TransactionDate = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, $"Stock updated for {product.Name}: {prevStock} → {newStock}.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, $"Error updating stock: {ex.Message}");
        }
    }
}
