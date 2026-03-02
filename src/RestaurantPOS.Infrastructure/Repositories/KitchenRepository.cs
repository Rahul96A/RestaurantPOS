using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Interfaces.Repositories;
using RestaurantPOS.Infrastructure.Data;

namespace RestaurantPOS.Infrastructure.Repositories;

public class KitchenRepository : BaseRepository<KitchenOrderTicket>, IKitchenRepository
{
    public KitchenRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<KitchenOrderTicket>> GetActiveKotsAsync(CancellationToken ct = default)
        => await DbSet
            .Where(k => k.Status != KotStatus.Served && k.Status != KotStatus.Cancelled)
            .Include(k => k.Items)
            .Include(k => k.Order)
            .OrderBy(k => k.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<KitchenOrderTicket>> GetByStationAsync(string station, CancellationToken ct = default)
        => await DbSet
            .Where(k => k.Station == station && k.Status != KotStatus.Served && k.Status != KotStatus.Cancelled)
            .Include(k => k.Items)
            .OrderBy(k => k.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<KitchenOrderTicket>> GetByStatusAsync(KotStatus status, CancellationToken ct = default)
        => await DbSet
            .Where(k => k.Status == status)
            .Include(k => k.Items)
            .OrderBy(k => k.CreatedAt)
            .ToListAsync(ct);

    public async Task<string> GenerateKotNumberAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var count = await DbSet.CountAsync(k => k.KotNumber.StartsWith($"KOT-{today}"), ct);
        return $"KOT-{today}-{(count + 1):D4}";
    }
}
