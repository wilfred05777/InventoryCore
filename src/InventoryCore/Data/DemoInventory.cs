using Microsoft.EntityFrameworkCore;

namespace InventoryCore.Data;

internal static class DemoInventory
{
    internal static async Task SeedAsync(InventoryDb db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (await db.Products.AnyAsync()) return;

        var entries = new (string Sku, string Name, string Category, long Cents, int Threshold, int Quantity)[]
        {
            ("PKG-101", "Kraft shipping box", "Packaging", 325, 30, 248),
            ("PKG-120", "Paper packing tape", "Packaging", 475, 20, 74),
            ("EQP-210", "Portable barcode scanner", "Equipment", 8900, 8, 5),
            ("EQP-240", "Desktop label printer", "Equipment", 12900, 4, 18),
            ("SUP-310", "Thermal label rolls", "Supplies", 1295, 15, 12),
            ("SUP-340", "Nitrile work gloves", "Supplies", 850, 20, 96),
            ("SUP-360", "Permanent markers", "Supplies", 215, 12, 42)
        };

        var today = DateOnly.FromDateTime(DateTime.Today);
        for (var index = 0; index < entries.Length; index++)
        {
            var entry = entries[index];
            var product = new Product
            {
                Sku = entry.Sku, Name = entry.Name, Category = entry.Category, PriceCents = entry.Cents,
                Threshold = entry.Threshold, Stock = entry.Quantity,
                Description = "Synthetic catalog item for the local demonstration."
            };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            db.Movements.Add(new StockMovement
            {
                ProductId = product.Id, Sku = product.Sku, ProductName = product.Name,
                Delta = entry.Quantity, Date = today.AddDays(-index - 1), Reference = $"DEMO-{100 + index}",
                Notes = "Demo opening stock", Balance = entry.Quantity
            });
        }

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}

