using RestaurantPOS.Application.DTOs.OnlineOrders;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.Services.Interfaces;

public interface IOnlineOrderService
{
    Task<OnlineOrderDto> IngestWebhookAsync(WebhookPayload payload, CancellationToken ct = default);
    Task<List<OnlineOrderDto>> GetByPlatformAsync(OnlinePlatform platform, CancellationToken ct = default);
    Task<List<OnlineOrderDto>> GetByStatusAsync(OnlineOrderStatus status, CancellationToken ct = default);
    Task<OnlineOrderDto> UpdateStatusAsync(Guid id, OnlineOrderStatus status, CancellationToken ct = default);
    Task<OnlineOrderDto> LinkToOrderAsync(Guid onlineOrderId, Guid posOrderId, CancellationToken ct = default);
}
