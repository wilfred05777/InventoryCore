using System.ComponentModel.DataAnnotations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace InventoryCore.Data;

public sealed class InventoryService(InventoryDb db)
{
    public Task<List<Product>> ProductsAsync(bool includeArchived = false) =>
        db.Products.AsNoTracking().Where(p => includeArchived || !p.Archived)
            .OrderBy(p => p.Name).ThenBy(p => p.Id).ToListAsync();

    public Task<List<StockMovement>> MovementsAsync(int? productId = null, int? limit = null)
    {
        IQueryable<StockMovement> query = db.Movements.AsNoTracking()
            .Where(m => productId == null || m.ProductId == productId)
            .OrderByDescending(m => m.Date).ThenByDescending(m => m.Id);
        return (limit is int count ? query.Take(count) : query).ToListAsync();
    }

    public async Task<int> CreateAsync(ProductInput input)
    {
        var product = Normalize(input);
        db.Products.Add(product);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException error) when (error.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            db.Entry(product).State = EntityState.Detached;
            throw DuplicateSku();
        }
        return product.Id;
    }

    public async Task UpdateAsync(int id, ProductInput input)
    {
        var product = Normalize(input);
        int updated;
        try
        {
            updated = await db.Products.Where(p => p.Id == id && !p.Archived)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.Sku, product.Sku)
                    .SetProperty(p => p.Name, product.Name)
                    .SetProperty(p => p.Category, product.Category)
                    .SetProperty(p => p.Description, product.Description)
                    .SetProperty(p => p.PriceCents, product.PriceCents)
                    .SetProperty(p => p.Threshold, product.Threshold));
        }
        catch (SqliteException error) when (error.SqliteExtendedErrorCode == 2067)
        {
            throw DuplicateSku();
        }
        if (updated == 0) throw Unavailable();
    }

    public async Task ArchiveAsync(int id)
    {
        var updated = await db.Products.Where(p => p.Id == id && !p.Archived)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.Archived, true));
        if (updated == 0) throw Unavailable();
    }

    public async Task MoveAsync(int id, MovementInput input)
    {
        Validate(input);
        if (id <= 0) throw new InventoryException("Choose an active product.");
        if (input.Date == default) throw new InventoryException("Enter a valid transaction date.");

        var quantity = input.Quantity;
        var outgoing = input.Outgoing;
        var delta = outgoing ? -quantity : quantity;
        var reference = input.Reference.Trim();
        var notes = input.Notes?.Trim() ?? "";

        await using var transaction = await db.Database.BeginTransactionAsync();
        // Check the balance in the same SQL statement that changes it.
        var active = db.Products.Where(p => p.Id == id && !p.Archived);
        var eligible = outgoing ? active.Where(p => p.Stock >= quantity)
            : active.Where(p => p.Stock <= int.MaxValue - quantity);
        var updated = await eligible.ExecuteUpdateAsync(setters => setters.SetProperty(p => p.Stock, p => p.Stock + delta));
        if (updated == 0)
        {
            if (!await active.AnyAsync()) throw Unavailable();
            throw new InventoryException(outgoing ? "Insufficient stock for this withdrawal." : "This movement would exceed the stock limit.");
        }

        var product = await active.AsNoTracking().SingleAsync();
        var movement = new StockMovement
        {
            ProductId = id, Sku = product.Sku, ProductName = product.Name, Balance = product.Stock,
            Delta = delta, Date = input.Date, Reference = reference, Notes = notes
        };
        db.Movements.Add(movement);
        try
        {
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        finally
        {
            db.Entry(movement).State = EntityState.Detached;
        }
    }

    private static Product Normalize(ProductInput input)
    {
        Validate(input);
        var priceCents = input.UnitPrice * 100m;
        if (decimal.Truncate(priceCents) != priceCents)
            throw new InventoryException("Unit price must have at most two decimal places.");
        return new Product
        {
            Sku = input.Sku.Trim().ToUpperInvariant(),
            Name = input.Name.Trim(),
            Category = input.Category.Trim(),
            Description = input.Description?.Trim() ?? "",
            PriceCents = (long)priceCents,
            Threshold = input.Threshold
        };
    }

    private static void Validate(object input)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(input, new ValidationContext(input), errors, validateAllProperties: true))
            throw new InventoryException(errors[0].ErrorMessage ?? "Check the supplied values.");
    }

    private static InventoryException DuplicateSku() => new("A product with this SKU already exists.");
    private static InventoryException Unavailable() => new("This product is unavailable or archived.");
}

