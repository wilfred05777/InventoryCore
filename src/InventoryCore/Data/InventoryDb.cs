using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace InventoryCore.Data;

public sealed class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public long PriceCents { get; set; }
    public int Threshold { get; set; }
    public int Stock { get; set; }
    public bool Archived { get; set; }
    public decimal UnitPrice => PriceCents / 100m;
    public decimal Value => UnitPrice * Stock;
    public bool IsLow => Stock <= Threshold;
}

public sealed class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Sku { get; set; } = "";
    public string ProductName { get; set; } = "";
    public int Delta { get; set; }
    public DateOnly Date { get; set; }
    public string Reference { get; set; } = "";
    public string Notes { get; set; } = "";
    public int Balance { get; set; }
}

public sealed class ProductInput
{
    [Required, StringLength(40)] public string Sku { get; set; } = "";
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(60)] public string Category { get; set; } = "";
    [StringLength(500)] public string Description { get; set; } = "";
    [Range(typeof(decimal), "0", "999999999.99")] public decimal UnitPrice { get; set; }
    [Range(0, int.MaxValue)] public int Threshold { get; set; }
}

public sealed class MovementInput
{
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
    public bool Outgoing { get; set; }
    [Required, StringLength(80)] public string Reference { get; set; } = "";
    [StringLength(500)] public string Notes { get; set; } = "";
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

public sealed class InventoryException(string message) : Exception(message);

public sealed class InventoryDb(DbContextOptions<InventoryDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> Movements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder model) => ConfigureModel(model);

    internal static void ConfigureModel(ModelBuilder model)
    {
        var products = model.Entity<Product>();
        products.ToTable("Products", table => table.HasCheckConstraint("CK_Products_Amounts",
            "Stock BETWEEN 0 AND 2147483647 AND Threshold BETWEEN 0 AND 2147483647 AND PriceCents >= 0"));
        products.HasIndex(x => x.Sku).IsUnique();
        products.Property(x => x.Sku).UseCollation("NOCASE");

        var movements = model.Entity<StockMovement>();
        movements.ToTable("Movements", table => table.HasCheckConstraint("CK_Movements_Amounts",
            "Delta <> 0 AND Balance BETWEEN 0 AND 2147483647"));
        movements.HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        movements.HasIndex(x => new { x.Date, x.Id });
    }
}

