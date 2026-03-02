using RestaurantPOS.Application.DTOs.Menu;
using RestaurantPOS.Application.Services.Interfaces;

namespace RestaurantPOS.Api.Endpoints;

public static class MenuEndpoints
{
    public static void MapMenuEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/menu").WithTags("Menu").RequireAuthorization();

        // Categories
        group.MapGet("/categories", async (IMenuService menuService, CancellationToken ct) =>
            Results.Ok(await menuService.GetCategoriesAsync(ct)));

        group.MapGet("/full", async (IMenuService menuService, CancellationToken ct) =>
            Results.Ok(await menuService.GetFullMenuAsync(ct)));

        group.MapPost("/categories", async (CreateCategoryRequest request, IMenuService menuService, CancellationToken ct) =>
            Results.Created("", await menuService.CreateCategoryAsync(request, ct)))
            .RequireAuthorization(p => p.RequireRole("Admin", "Manager"));

        group.MapPut("/categories/{id:guid}", async (Guid id, UpdateCategoryRequest request, IMenuService menuService, CancellationToken ct) =>
            Results.Ok(await menuService.UpdateCategoryAsync(id, request, ct)))
            .RequireAuthorization(p => p.RequireRole("Admin", "Manager"));

        group.MapDelete("/categories/{id:guid}", async (Guid id, IMenuService menuService, CancellationToken ct) =>
        {
            await menuService.DeleteCategoryAsync(id, ct);
            return Results.NoContent();
        }).RequireAuthorization(p => p.RequireRole("Admin", "Manager"));

        // Items
        group.MapGet("/items/available", async (IMenuService menuService, CancellationToken ct) =>
            Results.Ok(await menuService.GetAvailableItemsAsync(ct)));

        group.MapGet("/items/{id:guid}", async (Guid id, IMenuService menuService, CancellationToken ct) =>
            Results.Ok(await menuService.GetMenuItemAsync(id, ct)));

        group.MapPost("/items", async (CreateMenuItemRequest request, IMenuService menuService, CancellationToken ct) =>
            Results.Created("", await menuService.CreateMenuItemAsync(request, ct)))
            .RequireAuthorization(p => p.RequireRole("Admin", "Manager"));

        group.MapPut("/items/{id:guid}", async (Guid id, UpdateMenuItemRequest request, IMenuService menuService, CancellationToken ct) =>
            Results.Ok(await menuService.UpdateMenuItemAsync(id, request, ct)))
            .RequireAuthorization(p => p.RequireRole("Admin", "Manager"));

        group.MapDelete("/items/{id:guid}", async (Guid id, IMenuService menuService, CancellationToken ct) =>
        {
            await menuService.DeleteMenuItemAsync(id, ct);
            return Results.NoContent();
        }).RequireAuthorization(p => p.RequireRole("Admin", "Manager"));

        group.MapPost("/items/{id:guid}/toggle-online", async (Guid id, IMenuService menuService, CancellationToken ct) =>
        {
            await menuService.ToggleOnlineVisibilityAsync(id, ct);
            return Results.NoContent();
        }).RequireAuthorization(p => p.RequireRole("Admin", "Manager"));

        // Modifier Groups
        group.MapGet("/modifier-groups", async (IMenuService menuService, CancellationToken ct) =>
            Results.Ok(await menuService.GetModifierGroupsAsync(ct)));

        group.MapPost("/modifier-groups", async (CreateModifierGroupRequest request, IMenuService menuService, CancellationToken ct) =>
            Results.Created("", await menuService.CreateModifierGroupAsync(request, ct)))
            .RequireAuthorization(p => p.RequireRole("Admin", "Manager"));
    }
}
