using System.Globalization;
using InventoryCore.Data;

namespace InventoryCore.Components;

internal static class InventoryUi
{
    public static string Money(decimal value) => value.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
    public static string Signed(int value) => value.ToString("+#,0;-#,0;0");
    public static string Status(Product product) => product.Archived ? "Archived" : product.IsLow ? "Low stock" : "In stock";
    public static string StatusClass(Product product) => product.Archived ? "neutral" : product.IsLow ? "warning" : "positive";
}

