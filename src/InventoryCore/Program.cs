using System.Net;
using InventoryCore.Components;
using InventoryCore.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Serve the SDK's Blazor assets when running this local app from build output.
builder.WebHost.UseStaticWebAssets();
builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback,
    builder.Configuration.GetValue("Inventory:Port", 5189)));
builder.Services.AddRazorComponents().AddInteractiveServerComponents(options => options.DetailedErrors = false);
builder.Services.AddScoped<InventoryGateway>();

var databasePath = Path.GetFullPath(builder.Configuration["Inventory:DatabasePath"] ?? "inventory.db",
    builder.Environment.ContentRootPath);
var connection = new SqliteConnectionStringBuilder
{
    DataSource = databasePath,
    ForeignKeys = true,
    DefaultTimeout = 5
};
builder.Services.AddDbContextFactory<InventoryDb>(options => options.UseSqlite(connection.ConnectionString));

var app = builder.Build();

app.UseExceptionHandler("/Error", createScopeForErrors: true);
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDb>();
    await db.Database.MigrateAsync();
    if (app.Configuration.GetValue("Inventory:SeedDemo", true))
        await DemoInventory.SeedAsync(db);
}

await app.RunAsync();

