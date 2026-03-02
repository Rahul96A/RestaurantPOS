using RestaurantPOS.Application.DTOs.Inventory;
using RestaurantPOS.Application.Services.Interfaces;

namespace RestaurantPOS.Api.Endpoints;

public static class InventoryEndpoints
{
    public static void MapInventoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/inventory").WithTags("Inventory")
            .RequireAuthorization(p => p.RequireRole("Admin", "Manager"));

        // Stock
        group.MapGet("/stock", async (IInventoryService inventoryService, CancellationToken ct) =>
            Results.Ok(await inventoryService.GetAllStockItemsAsync(ct)));

        group.MapGet("/stock/low", async (IInventoryService inventoryService, CancellationToken ct) =>
            Results.Ok(await inventoryService.GetLowStockItemsAsync(ct)));

        group.MapPost("/stock", async (CreateStockItemRequest request, IInventoryService inventoryService, CancellationToken ct) =>
            Results.Created("", await inventoryService.CreateStockItemAsync(request, ct)));

        group.MapPut("/stock/{id:guid}", async (Guid id, UpdateStockItemRequest request, IInventoryService inventoryService, CancellationToken ct) =>
            Results.Ok(await inventoryService.UpdateStockItemAsync(id, request, ct)));

        group.MapDelete("/stock/{id:guid}", async (Guid id, IInventoryService inventoryService, CancellationToken ct) =>
        {
            await inventoryService.DeleteStockItemAsync(id, ct);
            return Results.NoContent();
        });

        // Suppliers
        group.MapGet("/suppliers", async (IInventoryService inventoryService, CancellationToken ct) =>
            Results.Ok(await inventoryService.GetSuppliersAsync(ct)));

        group.MapPost("/suppliers", async (CreateSupplierRequest request, IInventoryService inventoryService, CancellationToken ct) =>
            Results.Created("", await inventoryService.CreateSupplierAsync(request, ct)));

        // Purchase Orders
        group.MapPost("/purchase-orders", async (CreatePurchaseOrderRequest request, IInventoryService inventoryService, CancellationToken ct) =>
            Results.Created("", await inventoryService.CreatePurchaseOrderAsync(request, ct)));

        group.MapGet("/purchase-orders/{id:guid}", async (Guid id, IInventoryService inventoryService, CancellationToken ct) =>
            Results.Ok(await inventoryService.GetPurchaseOrderAsync(id, ct)));

        group.MapPost("/purchase-orders/{id:guid}/receive", async (Guid id, ReceivePurchaseOrderRequest request, IInventoryService inventoryService, CancellationToken ct) =>
            Results.Ok(await inventoryService.ReceivePurchaseOrderAsync(id, request, ct)));

        // Recipe Cost
        group.MapGet("/recipe-cost/{menuItemId:guid}", async (Guid menuItemId, IInventoryService inventoryService, CancellationToken ct) =>
            Results.Ok(await inventoryService.GetRecipeCostAsync(menuItemId, ct)));
    }
}
