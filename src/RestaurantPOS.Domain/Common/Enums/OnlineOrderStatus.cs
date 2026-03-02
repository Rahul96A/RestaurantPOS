namespace RestaurantPOS.Domain.Common.Enums;

public enum OnlineOrderStatus
{
    Received,
    Confirmed,
    Preparing,
    ReadyForPickup,
    Dispatched,
    Delivered,
    Cancelled,
    Rejected
}
