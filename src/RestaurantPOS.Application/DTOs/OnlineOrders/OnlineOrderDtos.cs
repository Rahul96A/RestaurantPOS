using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.DTOs.OnlineOrders;

public record OnlineOrderDto(
    Guid Id, string ExternalOrderId, OnlinePlatform Platform,
    OnlineOrderStatus Status, string CustomerName, string CustomerPhone,
    string? DeliveryAddress, decimal OrderTotal, string Currency,
    DateTime? PickupSlot, DateTime? DeliveredAt, Guid? LinkedOrderId, DateTime CreatedAt);

public record WebhookPayload(
    string ExternalOrderId, string Platform,
    string CustomerName, string CustomerPhone,
    string? DeliveryAddress, decimal OrderTotal,
    DateTime? PickupSlot, string? RawPayload);

public record UpdateOnlineOrderStatusRequest(OnlineOrderStatus Status);
