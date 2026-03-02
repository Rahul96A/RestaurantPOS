using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace RestaurantPOS.Api.Hubs;

[Authorize]
public class KitchenHub : Hub
{
    public async Task JoinStation(string station)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"station-{station}");
    }

    public async Task LeaveStation(string station)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"station-{station}");
    }

    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "kitchen-all");
        await base.OnConnectedAsync();
    }
}
