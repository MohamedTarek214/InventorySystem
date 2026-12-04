using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements", t =>
        {
            t.HasCheckConstraint("CK_StockMovements_Quantity", "[Quantity] <> 0");
            t.HasCheckConstraint("CK_StockMovements_StockAfter", "[StockAfter] >= 0");
        });

        builder.HasKey(m => m.Id);

        // Stored as text ("Sale") instead of an int.
        builder.Property(m => m.Type)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.UnitPrice)
            .HasPrecision(18, 2);

        builder.Property(m => m.Note)
            .HasMaxLength(200);

        builder.Property(m => m.PerformedBy)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(m => m.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(m => m.Product)
            .WithMany(p => p.StockMovements)
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.ProductId, m.CreatedAt })
            .HasDatabaseName("IX_StockMovements_Product_CreatedAt");
    }
}
