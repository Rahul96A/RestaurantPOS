using System.Security.Claims;
using RestaurantPOS.Application.DTOs.Auth;
using RestaurantPOS.Application.Services.Interfaces;

namespace RestaurantPOS.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/login", async (LoginRequest request, IAuthService authService, CancellationToken ct) =>
            Results.Ok(await authService.LoginAsync(request, ct)));

        group.MapPost("/refresh", async (RefreshTokenRequest request, IAuthService authService, CancellationToken ct) =>
            Results.Ok(await authService.RefreshTokenAsync(request, ct)));

        group.MapPost("/logout", async (HttpContext http, IAuthService authService, CancellationToken ct) =>
        {
            var userId = Guid.Parse(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var terminalId = http.Request.Headers["X-Terminal-Id"].FirstOrDefault() ?? "unknown";
            await authService.LogoutAsync(userId, terminalId, ct);
            return Results.NoContent();
        }).RequireAuthorization();
    }
}
