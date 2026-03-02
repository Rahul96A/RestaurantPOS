using System.Security.Claims;
using RestaurantPOS.Application.DTOs.CRM;
using RestaurantPOS.Application.Services.Interfaces;

namespace RestaurantPOS.Api.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/customers").WithTags("CRM & Loyalty").RequireAuthorization();

        group.MapGet("/search", async (string q, ICustomerService customerService, CancellationToken ct) =>
            Results.Ok(await customerService.SearchCustomersAsync(q, ct)));

        group.MapGet("/{id:guid}", async (Guid id, ICustomerService customerService, CancellationToken ct) =>
            Results.Ok(await customerService.GetCustomerAsync(id, ct)));

        group.MapPost("/", async (CreateCustomerRequest request, ICustomerService customerService, CancellationToken ct) =>
            Results.Created("", await customerService.CreateCustomerAsync(request, ct)));

        group.MapPut("/{id:guid}", async (Guid id, UpdateCustomerRequest request, ICustomerService customerService, CancellationToken ct) =>
            Results.Ok(await customerService.UpdateCustomerAsync(id, request, ct)));

        group.MapPost("/{id:guid}/adjust-points", async (Guid id, AdjustPointsRequest request, HttpContext http, ICustomerService customerService, CancellationToken ct) =>
        {
            var userId = Guid.Parse(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await customerService.AdjustPointsAsync(id, request, userId, ct);
            return Results.NoContent();
        }).RequireAuthorization(p => p.RequireRole("Admin", "Manager"));
    }
}
