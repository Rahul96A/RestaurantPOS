using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantPOS.Domain.Entities.Menu;

namespace RestaurantPOS.Infrastructure.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.ImageUrl).HasMaxLength(500);
        builder.HasMany(c => c.Items).WithOne(i => i.Category).HasForeignKey(i => i.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.HasKey(m => m.Id);
        builder.HasIndex(m => m.Sku).IsUnique();
        builder.Property(m => m.Name).HasMaxLength(200).IsRequired();
        builder.Property(m => m.Description).HasMaxLength(1000);
        builder.Property(m => m.Sku).HasMaxLength(50).IsRequired();
        builder.Property(m => m.Price).HasPrecision(18, 2);
        builder.Property(m => m.Currency).HasMaxLength(10).HasDefaultValue("INR");
        builder.Property(m => m.TaxRate).HasPrecision(5, 2);
        builder.Property(m => m.ImageUrl).HasMaxLength(500);
        builder.Property(m => m.KitchenStation).HasMaxLength(50);
    }
}

public class ModifierGroupConfiguration : IEntityTypeConfiguration<ModifierGroup>
{
    public void Configure(EntityTypeBuilder<ModifierGroup> builder)
    {
        builder.HasKey(g => g.Id);
        builder.Property(g => g.Name).HasMaxLength(100).IsRequired();
        builder.HasMany(g => g.Modifiers).WithOne(m => m.ModifierGroup).HasForeignKey(m => m.ModifierGroupId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ModifierConfiguration : IEntityTypeConfiguration<Modifier>
{
    public void Configure(EntityTypeBuilder<Modifier> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Name).HasMaxLength(100).IsRequired();
        builder.Property(m => m.PriceAdjustment).HasPrecision(18, 2);
    }
}

public class MenuItemModifierGroupConfiguration : IEntityTypeConfiguration<MenuItemModifierGroup>
{
    public void Configure(EntityTypeBuilder<MenuItemModifierGroup> builder)
    {
        builder.HasKey(x => new { x.MenuItemId, x.ModifierGroupId });
        builder.HasOne(x => x.MenuItem).WithMany(m => m.ModifierGroups).HasForeignKey(x => x.MenuItemId);
        builder.HasOne(x => x.ModifierGroup).WithMany(g => g.MenuItems).HasForeignKey(x => x.ModifierGroupId);
    }
}

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).HasMaxLength(200).IsRequired();
        builder.Property(r => r.YieldQuantity).HasPrecision(18, 4);
        builder.Property(r => r.YieldUnit).HasMaxLength(50);
        builder.HasOne(r => r.MenuItem).WithMany(m => m.Recipes).HasForeignKey(r => r.MenuItemId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(r => r.Ingredients).WithOne(i => i.Recipe).HasForeignKey(i => i.RecipeId).OnDelete(DeleteBehavior.Cascade);
    }
}
