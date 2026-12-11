using InventoryCore.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryCore.Tests;

public sealed class InventoryTests : IAsyncLifetime
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"inventory-{Guid.NewGuid():N}.db");
    private InventoryDb Open() => new(new DbContextOptionsBuilder<InventoryDb>()
        .UseSqlite($"Data Source={path};Pooling=False").Options);
    private static ProductInput Product(string sku = "KIT-01", decimal price = 12.50m) =>
        new() { Sku = sku, Name = "Test kit", Category = "Supplies", UnitPrice = price, Threshold = 3 };
    private static MovementInput Move(int quantity, bool outgoing = false) =>
        new() { Quantity = quantity, Outgoing = outgoing, Reference = "TEST-1", Date = new(2026, 1, 1) };

    public async Task InitializeAsync()
    {
        await using var db = Open();
        await db.Database.MigrateAsync();
    }

    public Task DisposeAsync()
    {
        File.Delete(path);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task CreationPersistsAcrossConnections()
    {
        int id;
        await using (var db = Open())
            id = await new InventoryService(db).CreateAsync(Product(" kit-01 "));
        await using var reopened = Open();
        var item = await reopened.Products.SingleAsync();
        Assert.Equal(id, item.Id);
        Assert.Equal("KIT-01", item.Sku);
        Assert.Equal(0, item.Stock);
    }

    [Fact]
    public async Task DuplicateSkuIsRejectedEvenAfterArchive()
    {
        await using var db = Open();
        var service = new InventoryService(db);
        var id = await service.CreateAsync(Product());
        await service.ArchiveAsync(id);
        await Assert.ThrowsAsync<InventoryException>(() => service.CreateAsync(Product("kit-01")));
    }

    [Fact]
    public async Task NegativePriceIsRejected()
    {
        await using var db = Open();
        await Assert.ThrowsAsync<InventoryException>(() => new InventoryService(db).CreateAsync(Product(price: -1)));
        Assert.Empty(await db.Products.ToListAsync());
    }

    [Theory]
    [InlineData(2, 3)]
    [InlineData(5, 0)]
    public async Task StockInAndOutMaintainLedger(int quantity, int remaining)
    {
        await using var db = Open();
        var service = new InventoryService(db);
        var id = await service.CreateAsync(Product());
        await service.MoveAsync(id, Move(5));
        Assert.Equal(5, (await db.Products.AsNoTracking().SingleAsync()).Stock);
        await service.MoveAsync(id, Move(quantity, true));
        Assert.Equal(remaining, (await db.Products.AsNoTracking().SingleAsync()).Stock);
        var ledger = await db.Movements.OrderBy(x => x.Id).ToListAsync();
        Assert.Equal(new[] { 5, -quantity }, ledger.Select(x => x.Delta));
        Assert.Equal(remaining, ledger.Sum(x => x.Delta));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(1, true)]
    public async Task RejectedMovementChangesNeitherTable(int quantity, bool outgoing)
    {
        await using var db = Open();
        var service = new InventoryService(db);
        var id = await service.CreateAsync(Product());
        await Assert.ThrowsAsync<InventoryException>(() => service.MoveAsync(id, Move(quantity, outgoing)));
        Assert.Equal(0, (await db.Products.AsNoTracking().SingleAsync()).Stock);
        Assert.False(await db.Movements.AnyAsync());
    }

    [Fact]
    public async Task LedgerInsertFailureRollsBackBalance()
    {
        await using var db = Open();
        var service = new InventoryService(db);
        var id = await service.CreateAsync(Product());
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER reject_test_movement BEFORE INSERT ON Movements
            BEGIN SELECT RAISE(ABORT, 'test rejection'); END;
            """);
        await Assert.ThrowsAsync<DbUpdateException>(() => service.MoveAsync(id, Move(4)));
        Assert.Equal(0, (await db.Products.AsNoTracking().SingleAsync()).Stock);
        Assert.False(await db.Movements.AnyAsync());
    }

    [Fact]
    public async Task ConcurrentWithdrawalsCannotOversell()
    {
        await using var db = Open();
        var service = new InventoryService(db);
        var id = await service.CreateAsync(Product());
        await service.MoveAsync(id, Move(5));
        using var barrier = new Barrier(2);
        async Task<bool> Withdraw()
        {
            await using var connection = Open();
            Assert.True(barrier.SignalAndWait(TimeSpan.FromSeconds(10)));
            try { await new InventoryService(connection).MoveAsync(id, Move(4, true)); return true; }
            catch (InventoryException) { return false; }
        }
        var outcomes = await Task.WhenAll(Task.Run(Withdraw), Task.Run(Withdraw));
        Assert.Single(outcomes, value => value);
        Assert.Equal(1, (await db.Products.AsNoTracking().SingleAsync()).Stock);
        Assert.Equal(2, await db.Movements.CountAsync());
    }

    [Fact]
    public async Task LowStockValuationAndArchiveUseConsistentRules()
    {
        await using var db = Open();
        var service = new InventoryService(db);
        var id = await service.CreateAsync(Product());
        await service.MoveAsync(id, Move(3));
        var item = await db.Products.AsNoTracking().SingleAsync();
        Assert.True(item.IsLow);
        Assert.Equal(37.50m, item.Value);
        await service.UpdateAsync(id, new ProductInput { Sku = "KIT-02", Name = "New name", Category = "Supplies" });
        await service.ArchiveAsync(id);
        Assert.Empty(await service.ProductsAsync());
        var movement = Assert.Single(await service.MovementsAsync());
        Assert.Equal("KIT-01", movement.Sku);
        Assert.Equal("Test kit", movement.ProductName);
    }
}

