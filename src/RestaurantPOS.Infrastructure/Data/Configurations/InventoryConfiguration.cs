using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantPOS.Domain.Entities.Inventory;

namespace RestaurantPOS.Infrastructure.Data.Configurations;

public class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.HasKey(s => s.Id);
        builder.HasIndex(s => s.Sku).IsUnique();
        builder.Property(s => s.Name).HasMaxLength(200).IsRequired();
        builder.Property(s => s.Sku).HasMaxLength(50).IsRequired();
        builder.Property(s => s.Unit).HasMaxLength(20);
        builder.Property(s => s.CurrentStock).HasPrecision(18, 4);
        builder.Property(s => s.MinimumStock).HasPrecision(18, 4);
        builder.Property(s => s.CostPerUnit).HasPrecision(18, 4);
        builder.Property(s => s.Currency).HasMaxLength(10).HasDefaultValue("INR");
        builder.Ignore(s => s.IsLowStock);

        builder.HasOne(s => s.Supplier).WithMany(sp => sp.StockItems).HasForeignKey(s => s.SupplierId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(200).IsRequired();
        builder.Property(s => s.ContactPerson).HasMaxLength(200);
        builder.Property(s => s.Email).HasMaxLength(200);
        builder.Property(s => s.Phone).HasMaxLength(20);
        builder.Property(s => s.Address).HasMaxLength(500);
        builder.Property(s => s.GstNumber).HasMaxLength(20);
    }
}

public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.HasKey(p => p.Id);
        builder.HasIndex(p => p.PoNumber).IsUnique();
        builder.Property(p => p.PoNumber).HasMaxLength(50).IsRequired();
        builder.Property(p => p.TotalAmount).HasPrecision(18, 2);
        builder.Property(p => p.Currency).HasMaxLength(10).HasDefaultValue("INR");
        builder.Property(p => p.Notes).HasMaxLength(1000);

        builder.HasOne(p => p.Supplier).WithMany(s => s.PurchaseOrders).HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.Items).WithOne(i => i.PurchaseOrder).HasForeignKey(i => i.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.OrderedQuantity).HasPrecision(18, 4);
        builder.Property(i => i.ReceivedQuantity).HasPrecision(18, 4);
        builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        builder.Property(i => i.TotalPrice).HasPrecision(18, 2);
        builder.Property(i => i.Unit).HasMaxLength(20);
    }
}

public class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Quantity).HasPrecision(18, 4);
        builder.Property(i => i.Unit).HasMaxLength(20);
        builder.HasOne(i => i.StockItem).WithMany(s => s.RecipeIngredients).HasForeignKey(i => i.StockItemId).OnDelete(DeleteBehavior.Restrict);
    }
}
