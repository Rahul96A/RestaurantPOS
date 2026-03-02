using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantPOS.Domain.Entities.OnlineOrders;

namespace RestaurantPOS.Infrastructure.Data.Configurations;

public class OnlineOrderConfiguration : IEntityTypeConfiguration<OnlineOrder>
{
    public void Configure(EntityTypeBuilder<OnlineOrder> builder)
    {
        builder.HasKey(o => o.Id);
        builder.HasIndex(o => new { o.ExternalOrderId, o.Platform }).IsUnique();

        builder.Property(o => o.ExternalOrderId).HasMaxLength(100).IsRequired();
        builder.Property(o => o.CustomerName).HasMaxLength(200);
        builder.Property(o => o.CustomerPhone).HasMaxLength(20);
        builder.Property(o => o.DeliveryAddress).HasMaxLength(500);
        builder.Property(o => o.OrderTotal).HasPrecision(18, 2);
        builder.Property(o => o.Currency).HasMaxLength(10).HasDefaultValue("INR");

        builder.HasOne(o => o.LinkedOrder).WithMany().HasForeignKey(o => o.LinkedOrderId).OnDelete(DeleteBehavior.SetNull);
    }
}
