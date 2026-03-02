using System.Security.Claims;
using RestaurantPOS.Application.DTOs.Billing;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Api.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Orders").RequireAuthorization();

        group.MapPost("/", async (CreateOrderRequest request, HttpContext http, IOrderService orderService, CancellationToken ct) =>
        {
            var userId = Guid.Parse(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = await orderService.CreateOrderAsync(request, userId, ct);
            return Results.Created($"/api/orders/{order.Id}", order);
        });

        group.MapGet("/{id:guid}", async (Guid id, IOrderService orderService, CancellationToken ct) =>
            Results.Ok(await orderService.GetOrderAsync(id, ct)));

        group.MapGet("/terminal/{terminalId}", async (string terminalId, IOrderService orderService, CancellationToken ct) =>
            Results.Ok(await orderService.GetOrdersByTerminalAsync(terminalId, ct)));

        group.MapGet("/status/{status}", async (OrderStatus status, IOrderService orderService, CancellationToken ct) =>
            Results.Ok(await orderService.GetOrdersByStatusAsync(status, ct)));

        group.MapGet("/date-range", async (DateTime from, DateTime to, IOrderService orderService, CancellationToken ct) =>
            Results.Ok(await orderService.GetOrdersByDateRangeAsync(from, to, ct)));

        group.MapPost("/{id:guid}/confirm", async (Guid id, IOrderService orderService, CancellationToken ct) =>
            Results.Ok(await orderService.ConfirmOrderAsync(id, ct)));

        group.MapPost("/{id:guid}/cancel", async (Guid id, IOrderService orderService, CancellationToken ct) =>
            Results.Ok(await orderService.CancelOrderAsync(id, ct)));

        group.MapPost("/{id:guid}/complete", async (Guid id, IOrderService orderService, CancellationToken ct) =>
            Results.Ok(await orderService.CompleteOrderAsync(id, ct)));

        group.MapPost("/{id:guid}/payments", async (Guid id, AddPaymentRequest request, IOrderService orderService, CancellationToken ct) =>
            Results.Ok(await orderService.AddPaymentAsync(id, request, ct)));
    }
}
