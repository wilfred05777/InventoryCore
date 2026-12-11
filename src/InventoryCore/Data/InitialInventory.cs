using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace InventoryCore.Data;

[DbContext(typeof(InventoryDb))]
[Migration("20261210000100_InitialInventory")]
public sealed class InitialInventory : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.CreateTable("Products", table => new
        {
            Id = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true),
            Sku = table.Column<string>("TEXT", collation: "NOCASE"),
            Name = table.Column<string>("TEXT"),
            Description = table.Column<string>("TEXT"),
            Category = table.Column<string>("TEXT"),
            PriceCents = table.Column<long>("INTEGER"),
            Threshold = table.Column<int>("INTEGER"),
            Stock = table.Column<int>("INTEGER"),
            Archived = table.Column<bool>("INTEGER")
        }, constraints: table =>
        {
            table.PrimaryKey("PK_Products", x => x.Id);
            table.CheckConstraint("CK_Products_Amounts",
                "Stock BETWEEN 0 AND 2147483647 AND Threshold BETWEEN 0 AND 2147483647 AND PriceCents >= 0");
        });
        migration.CreateTable("Movements", table => new
        {
            Id = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true),
            ProductId = table.Column<int>("INTEGER"),
            Sku = table.Column<string>("TEXT"),
            ProductName = table.Column<string>("TEXT"),
            Delta = table.Column<int>("INTEGER"),
            Date = table.Column<DateOnly>("TEXT"),
            Reference = table.Column<string>("TEXT"),
            Notes = table.Column<string>("TEXT"),
            Balance = table.Column<int>("INTEGER")
        }, constraints: table =>
        {
            table.PrimaryKey("PK_Movements", x => x.Id);
            table.ForeignKey("FK_Movements_Products_ProductId", x => x.ProductId, "Products", "Id",
                onDelete: ReferentialAction.Restrict);
            table.CheckConstraint("CK_Movements_Amounts", "Delta <> 0 AND Balance BETWEEN 0 AND 2147483647");
        });
        migration.CreateIndex("IX_Products_Sku", "Products", "Sku", unique: true);
        migration.CreateIndex("IX_Movements_ProductId", "Movements", "ProductId");
        migration.CreateIndex("IX_Movements_Date_Id", "Movements", new[] { "Date", "Id" });
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.DropTable("Movements");
        migration.DropTable("Products");
    }
}

[DbContext(typeof(InventoryDb))]
public sealed class InventorySnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder model)
    {
        model.HasAnnotation("ProductVersion", "10.0.16");
        model.Entity("InventoryCore.Data.Product", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property<string>("Sku").IsRequired().HasColumnType("TEXT").UseCollation("NOCASE");
            entity.Property<string>("Name").IsRequired().HasColumnType("TEXT");
            entity.Property<string>("Description").IsRequired().HasColumnType("TEXT");
            entity.Property<string>("Category").IsRequired().HasColumnType("TEXT");
            entity.Property<long>("PriceCents").HasColumnType("INTEGER");
            entity.Property<int>("Threshold").HasColumnType("INTEGER");
            entity.Property<int>("Stock").HasColumnType("INTEGER");
            entity.Property<bool>("Archived").HasColumnType("INTEGER");
            entity.HasKey("Id");
            entity.HasIndex("Sku").IsUnique();
            entity.ToTable("Products", table => table.HasCheckConstraint("CK_Products_Amounts",
                "Stock BETWEEN 0 AND 2147483647 AND Threshold BETWEEN 0 AND 2147483647 AND PriceCents >= 0"));
        });
        model.Entity("InventoryCore.Data.StockMovement", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property<int>("ProductId").HasColumnType("INTEGER");
            entity.Property<string>("Sku").IsRequired().HasColumnType("TEXT");
            entity.Property<string>("ProductName").IsRequired().HasColumnType("TEXT");
            entity.Property<int>("Delta").HasColumnType("INTEGER");
            entity.Property<DateOnly>("Date").HasColumnType("TEXT");
            entity.Property<string>("Reference").IsRequired().HasColumnType("TEXT");
            entity.Property<string>("Notes").IsRequired().HasColumnType("TEXT");
            entity.Property<int>("Balance").HasColumnType("INTEGER");
            entity.HasKey("Id");
            entity.HasIndex("ProductId");
            entity.HasIndex("Date", "Id");
            entity.ToTable("Movements", table => table.HasCheckConstraint("CK_Movements_Amounts",
                "Delta <> 0 AND Balance BETWEEN 0 AND 2147483647"));
            entity.HasOne("InventoryCore.Data.Product").WithMany().HasForeignKey("ProductId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
    }
}

