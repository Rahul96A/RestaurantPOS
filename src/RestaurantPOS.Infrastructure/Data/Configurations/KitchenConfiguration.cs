using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantPOS.Domain.Entities.Kitchen;

namespace RestaurantPOS.Infrastructure.Data.Configurations;

public class KitchenOrderTicketConfiguration : IEntityTypeConfiguration<KitchenOrderTicket>
{
    public void Configure(EntityTypeBuilder<KitchenOrderTicket> builder)
    {
        builder.HasKey(k => k.Id);
        builder.HasIndex(k => k.KotNumber).IsUnique();
        builder.HasIndex(k => k.Status);

        builder.Property(k => k.KotNumber).HasMaxLength(50).IsRequired();
        builder.Property(k => k.Station).HasMaxLength(50);
        builder.Property(k => k.Notes).HasMaxLength(500);

        builder.HasOne(k => k.Order).WithMany().HasForeignKey(k => k.OrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(k => k.Items).WithOne(i => i.KitchenOrderTicket).HasForeignKey(i => i.KitchenOrderTicketId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class KotItemConfiguration : IEntityTypeConfiguration<KotItem>
{
    public void Configure(EntityTypeBuilder<KotItem> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.ItemName).HasMaxLength(200).IsRequired();
        builder.Property(i => i.Modifiers).HasMaxLength(1000);
        builder.Property(i => i.SpecialInstructions).HasMaxLength(500);
    }
}
