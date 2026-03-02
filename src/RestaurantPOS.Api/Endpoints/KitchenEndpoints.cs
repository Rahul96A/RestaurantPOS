using Microsoft.AspNetCore.SignalR;
using RestaurantPOS.Api.Hubs;
using RestaurantPOS.Application.DTOs.Kitchen;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Api.Endpoints;

public static class KitchenEndpoints
{
    public static void MapKitchenEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/kitchen").WithTags("KOT & Kitchen").RequireAuthorization();

        group.MapPost("/kot/{orderId:guid}", async (Guid orderId, IKitchenService kitchenService, IHubContext<KitchenHub> hub, CancellationToken ct) =>
        {
            var kot = await kitchenService.CreateKotAsync(orderId, ct);
            await hub.Clients.Group("kitchen-all").SendAsync("NewKot", kot, ct);
            if (kot.Station is not null)
                await hub.Clients.Group($"station-{kot.Station}").SendAsync("NewKot", kot, ct);
            return Results.Created($"/api/kitchen/kot/{kot.Id}", kot);
        });

        group.MapGet("/active", async (IKitchenService kitchenService, CancellationToken ct) =>
            Results.Ok(await kitchenService.GetActiveKotsAsync(ct)));

        group.MapGet("/station/{station}", async (string station, IKitchenService kitchenService, CancellationToken ct) =>
            Results.Ok(await kitchenService.GetKotsByStationAsync(station, ct)));

        group.MapPut("/kot/{id:guid}/status", async (Guid id, UpdateKotStatusRequest request, IKitchenService kitchenService, IHubContext<KitchenHub> hub, CancellationToken ct) =>
        {
            var kot = await kitchenService.UpdateKotStatusAsync(id, request.Status, ct);
            await hub.Clients.Group("kitchen-all").SendAsync("KotUpdated", kot, ct);
            return Results.Ok(kot);
        });

        group.MapPut("/kot/{kotId:guid}/items/{itemId:guid}/status", async (Guid kotId, Guid itemId, UpdateKotStatusRequest request, IKitchenService kitchenService, IHubContext<KitchenHub> hub, CancellationToken ct) =>
        {
            var kot = await kitchenService.UpdateKotItemStatusAsync(kotId, itemId, request.Status, ct);
            await hub.Clients.Group("kitchen-all").SendAsync("KotItemUpdated", kot, ct);
            return Results.Ok(kot);
        });
    }
}
