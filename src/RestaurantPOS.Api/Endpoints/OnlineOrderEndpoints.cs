using RestaurantPOS.Application.DTOs.OnlineOrders;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Api.Endpoints;

public static class OnlineOrderEndpoints
{
    public static void MapOnlineOrderEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/online-orders").WithTags("Online Orders").RequireAuthorization();

        // Webhook ingestion (would typically use API key auth instead of JWT)
        group.MapPost("/webhook", async (WebhookPayload payload, IOnlineOrderService onlineOrderService, CancellationToken ct) =>
            Results.Ok(await onlineOrderService.IngestWebhookAsync(payload, ct)));

        group.MapGet("/platform/{platform}", async (OnlinePlatform platform, IOnlineOrderService onlineOrderService, CancellationToken ct) =>
            Results.Ok(await onlineOrderService.GetByPlatformAsync(platform, ct)));

        group.MapGet("/status/{status}", async (OnlineOrderStatus status, IOnlineOrderService onlineOrderService, CancellationToken ct) =>
            Results.Ok(await onlineOrderService.GetByStatusAsync(status, ct)));

        group.MapPut("/{id:guid}/status", async (Guid id, UpdateOnlineOrderStatusRequest request, IOnlineOrderService onlineOrderService, CancellationToken ct) =>
            Results.Ok(await onlineOrderService.UpdateStatusAsync(id, request.Status, ct)));

        group.MapPost("/{id:guid}/link/{posOrderId:guid}", async (Guid id, Guid posOrderId, IOnlineOrderService onlineOrderService, CancellationToken ct) =>
            Results.Ok(await onlineOrderService.LinkToOrderAsync(id, posOrderId, ct)));
    }
}
