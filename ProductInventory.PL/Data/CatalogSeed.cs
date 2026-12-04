using Microsoft.EntityFrameworkCore;
using ProductInventory.DAL.Data;
using ProductInventory.DAL.Entities;

namespace ProductInventory.PL.Data;

public static class CatalogSeed
{
    /// <summary>
    /// 1) Creates the default categories when the Categories table is empty.
    /// 2) When "SeedDemoData" is true and there are no products yet, adds sample suppliers, products and
    ///    stock history so the dashboard has something to show.
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { Name = "Electronics" },
                new Category { Name = "Grocery", RequiresExpiryDate = true },
                new Category { Name = "Clothing" },
                new Category { Name = "Stationery" },
                new Category { Name = "Other" });

            await context.SaveChangesAsync();
        }

        if (configuration.GetValue<bool>("SeedDemoData") && !await context.Products.AnyAsync())
        {
            await SeedDemoDataAsync(context);
        }
    }

    private static async Task SeedDemoDataAsync(AppDbContext context)
    {
        var categories = await context.Categories.ToDictionaryAsync(c => c.Name);

        // The demo products need these categories; skip quietly if somebody renamed or deleted them.
        var required = new[] { "Electronics", "Grocery", "Clothing", "Stationery", "Other" };
        if (required.Any(name => !categories.ContainsKey(name)))
        {
            return;
        }

        var nile = new Supplier { Name = "Nile Electronics Co.", Phone = "+20 2 5555 0101", Email = "sales@nile-electronics.example" };
        var delta = new Supplier { Name = "Delta Foods", Phone = "+20 2 5555 0102", Email = "orders@delta-foods.example" };
        var cairo = new Supplier { Name = "Cairo Textiles", Phone = "+20 2 5555 0103", Email = "info@cairo-textiles.example" };
        var pyramid = new Supplier { Name = "Pyramid Stationery", Phone = "+20 2 5555 0104", Email = "hello@pyramid-stationery.example" };
        context.Suppliers.AddRange(nile, delta, cairo, pyramid);

        var today = DateTime.Today;

        // history: (days ago, movement type, signed quantity). Sales are negative.
        context.Products.AddRange(
            // Electronics
            Make("Wireless Mouse", "ELC-0001", 349.00m, categories["Electronics"], nile, null, 40,
                (20, StockMovementType.Sale, -6), (12, StockMovementType.Sale, -9),
                (8, StockMovementType.Restock, 20), (3, StockMovementType.Sale, -12)),
            Make("USB-C Cable 1m", "ELC-0002", 89.50m, categories["Electronics"], nile, null, 60,
                (15, StockMovementType.Sale, -25), (7, StockMovementType.Sale, -22), (2, StockMovementType.Sale, -9)),
            Make("Bluetooth Speaker", "ELC-0003", 1299.00m, categories["Electronics"], nile, null, 12,
                (10, StockMovementType.Sale, -4), (4, StockMovementType.Sale, -8)),
            Make("24-inch Monitor", "ELC-0004", 4750.00m, categories["Electronics"], nile, null, 8,
                (9, StockMovementType.Sale, -2)),

            // Grocery (expiry date required)
            Make("Olive Oil 1L", "GRC-0001", 225.00m, categories["Grocery"], delta, today.AddDays(12), 30,
                (14, StockMovementType.Sale, -10), (5, StockMovementType.Sale, -8)),
            Make("Pasta 500g", "GRC-0002", 18.50m, categories["Grocery"], delta, today.AddDays(20), 100,
                (18, StockMovementType.Sale, -45), (6, StockMovementType.Sale, -30)),
            Make("Orange Juice 1L", "GRC-0003", 32.00m, categories["Grocery"], delta, today.AddDays(-3), 24,
                (16, StockMovementType.Sale, -10)),
            Make("Basmati Rice 5kg", "GRC-0004", 310.00m, categories["Grocery"], delta, today.AddDays(180), 50,
                (11, StockMovementType.Sale, -11), (4, StockMovementType.Restock, 15)),

            // Clothing
            Make("Cotton T-Shirt", "CLO-0001", 220.00m, categories["Clothing"], cairo, null, 35,
                (13, StockMovementType.Sale, -10), (5, StockMovementType.Sale, -9)),
            Make("Denim Jeans", "CLO-0002", 640.00m, categories["Clothing"], cairo, null, 20,
                (10, StockMovementType.Sale, -17)),

            // Stationery
            Make("A4 Paper Ream", "STN-0001", 115.00m, categories["Stationery"], pyramid, null, 80,
                (19, StockMovementType.Sale, -30), (8, StockMovementType.Sale, -25), (3, StockMovementType.Restock, 40)),
            Make("Ballpoint Pens (box of 50)", "STN-0002", 95.00m, categories["Stationery"], pyramid, null, 25,
                (6, StockMovementType.Sale, -3)),

            // Other
            Make("Reusable Shopping Bag", "OTH-0001", 25.00m, categories["Other"], null, null, 4));

        await context.SaveChangesAsync();
    }

    /// <summary>Builds a product whose stock and stock history agree with each other.</summary>
    private static Product Make(
        string name, string sku, decimal price, Category category, Supplier? supplier, DateTime? expiryDate,
        int initialStock, params (int DaysAgo, StockMovementType Type, int Quantity)[] history)
    {
        var now = DateTime.UtcNow;

        var product = new Product
        {
            Name = name,
            SKU = sku,
            Price = price,
            Category = category,
            Supplier = supplier,
            ExpiryDate = expiryDate,
            CreatedAt = now.AddDays(-30)
        };

        var stock = initialStock;

        product.StockMovements.Add(new StockMovement
        {
            Type = StockMovementType.Initial,
            Quantity = initialStock,
            StockAfter = initialStock,
            Note = "Initial stock",
            PerformedBy = "seed",
            CreatedAt = now.AddDays(-30)
        });

        // Oldest first, so StockAfter is the running total.
        foreach (var step in history.OrderByDescending(h => h.DaysAgo))
        {
            stock += step.Quantity;

            product.StockMovements.Add(new StockMovement
            {
                Type = step.Type,
                Quantity = step.Quantity,
                StockAfter = stock,
                UnitPrice = step.Type == StockMovementType.Sale ? price : null,
                PerformedBy = "seed",
                CreatedAt = now.AddDays(-step.DaysAgo)
            });
        }

        product.StockQuantity = stock;
        return product;
    }
}
