using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.OnlineOrders;
using RestaurantPOS.Domain.Interfaces.Repositories;
using RestaurantPOS.Infrastructure.Data;

namespace RestaurantPOS.Infrastructure.Repositories;

public class OnlineOrderRepository : BaseRepository<OnlineOrder>, IOnlineOrderRepository
{
    public OnlineOrderRepository(AppDbContext context) : base(context) { }

    public async Task<OnlineOrder?> GetByExternalIdAsync(string externalId, OnlinePlatform platform, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(o => o.ExternalOrderId == externalId && o.Platform == platform, ct);

    public async Task<IReadOnlyList<OnlineOrder>> GetByPlatformAsync(OnlinePlatform platform, CancellationToken ct = default)
        => await DbSet.Where(o => o.Platform == platform)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<OnlineOrder>> GetByStatusAsync(OnlineOrderStatus status, CancellationToken ct = default)
        => await DbSet.Where(o => o.Status == status)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);
}
