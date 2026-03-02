using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Billing;

namespace RestaurantPOS.Domain.Entities.Kitchen;

public class KitchenOrderTicket : BaseEntity
{
    public string KotNumber { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public KotStatus Status { get; set; } = KotStatus.Received;
    public string? Station { get; set; }
    public string? Notes { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public DateTime? ServedAt { get; set; }
    public int EstimatedMinutes { get; set; }

    // Navigation
    public Order Order { get; set; } = null!;
    public ICollection<KotItem> Items { get; set; } = [];

    public void MarkPreparing()
    {
        Status = KotStatus.Preparing;
        AcceptedAt = DateTime.UtcNow;
    }

    public void MarkReady()
    {
        Status = KotStatus.Ready;
        ReadyAt = DateTime.UtcNow;
    }

    public void MarkServed()
    {
        Status = KotStatus.Served;
        ServedAt = DateTime.UtcNow;
    }
}
