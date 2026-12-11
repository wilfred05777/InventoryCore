using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace InventoryCore.Data;

// A Blazor circuit can outlive many operations. Each operation owns its database context.
public sealed class InventoryGateway(IDbContextFactory<InventoryDb> factory, ILogger<InventoryGateway> logger)
{
    public Task<List<Product>> ProductsAsync(bool includeArchived = false) => ExecuteAsync(db =>
        new InventoryService(db).ProductsAsync(includeArchived));

    public Task<Product?> FindAsync(int id) => ExecuteAsync(db =>
        db.Products.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id));

    public Task<List<StockMovement>> MovementsAsync(int? productId = null, int? limit = null) => ExecuteAsync(db =>
        new InventoryService(db).MovementsAsync(productId, limit));

    public Task<int> CreateAsync(ProductInput input) => ExecuteAsync(db => new InventoryService(db).CreateAsync(input));
    public Task UpdateAsync(int id, ProductInput input) => WriteAsync(service => service.UpdateAsync(id, input));
    public Task ArchiveAsync(int id) => WriteAsync(service => service.ArchiveAsync(id));
    public Task MoveAsync(int id, MovementInput input) => WriteAsync(service => service.MoveAsync(id, input));

    private Task WriteAsync(Func<InventoryService, Task> operation) => ExecuteAsync(async db =>
    {
        await operation(new InventoryService(db));
        return true;
    });

    private async Task<T> ExecuteAsync<T>(Func<InventoryDb, Task<T>> operation)
    {
        await using var db = await factory.CreateDbContextAsync();
        try { return await operation(db); }
        catch (Exception exception) when (exception is DbUpdateException or SqliteException)
        {
            logger.LogError(exception, "Inventory database operation failed.");
            throw new InventoryException("The inventory database could not complete the operation. Try again.");
        }
    }
}

