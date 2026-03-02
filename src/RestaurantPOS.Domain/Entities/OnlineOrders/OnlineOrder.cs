using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Billing;

namespace RestaurantPOS.Domain.Entities.OnlineOrders;

public class OnlineOrder : BaseEntity
{
    public string ExternalOrderId { get; set; } = string.Empty;
    public OnlinePlatform Platform { get; set; }
    public OnlineOrderStatus Status { get; set; } = OnlineOrderStatus.Received;
    public Guid? LinkedOrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string? DeliveryAddress { get; set; }
    public decimal OrderTotal { get; set; }
    public string Currency { get; set; } = "INR";
    public DateTime? PickupSlot { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public string? RawPayload { get; set; } // Original webhook JSON

    // Navigation
    public Order? LinkedOrder { get; set; }

    public void Confirm() => Status = OnlineOrderStatus.Confirmed;
    public void MarkPreparing() => Status = OnlineOrderStatus.Preparing;
    public void MarkDispatched() => Status = OnlineOrderStatus.Dispatched;
    public void MarkDelivered()
    {
        Status = OnlineOrderStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
    }
    public void Reject() => Status = OnlineOrderStatus.Rejected;
}
