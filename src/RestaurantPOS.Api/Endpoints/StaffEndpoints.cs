using System.Security.Claims;
using RestaurantPOS.Application.DTOs.Staff;
using RestaurantPOS.Application.Services.Interfaces;

namespace RestaurantPOS.Api.Endpoints;

public static class StaffEndpoints
{
    public static void MapStaffEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/staff").WithTags("Staff & Access")
            .RequireAuthorization(p => p.RequireRole("Admin"));

        group.MapGet("/", async (IStaffService staffService, CancellationToken ct) =>
            Results.Ok(await staffService.GetAllUsersAsync(ct)));

        group.MapGet("/{id:guid}", async (Guid id, IStaffService staffService, CancellationToken ct) =>
            Results.Ok(await staffService.GetUserAsync(id, ct)));

        group.MapPost("/", async (CreateUserRequest request, IStaffService staffService, CancellationToken ct) =>
            Results.Created("", await staffService.CreateUserAsync(request, ct)));

        group.MapPut("/{id:guid}", async (Guid id, UpdateUserRequest request, IStaffService staffService, CancellationToken ct) =>
            Results.Ok(await staffService.UpdateUserAsync(id, request, ct)));

        group.MapPost("/change-password", async (ChangePasswordRequest request, HttpContext http, IStaffService staffService, CancellationToken ct) =>
        {
            var userId = Guid.Parse(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await staffService.ChangePasswordAsync(userId, request, ct);
            return Results.NoContent();
        }).RequireAuthorization(); // Any authenticated user can change their own password

        group.MapGet("/audit-logs", async (Guid? userId, int take, IStaffService staffService, CancellationToken ct) =>
            Results.Ok(await staffService.GetAuditLogsAsync(userId, take, ct)));
    }
}
