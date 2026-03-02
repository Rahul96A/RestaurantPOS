using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Domain.Entities.Kitchen;

public class KotItem : BaseEntity
{
    public Guid KitchenOrderTicketId { get; set; }
    public Guid MenuItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public string? Modifiers { get; set; }
    public string? SpecialInstructions { get; set; }
    public KotStatus Status { get; set; } = KotStatus.Received;

    // Navigation
    public KitchenOrderTicket KitchenOrderTicket { get; set; } = null!;
}
