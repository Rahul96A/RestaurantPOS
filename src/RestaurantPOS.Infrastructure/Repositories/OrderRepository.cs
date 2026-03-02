using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Interfaces.Repositories;
using RestaurantPOS.Infrastructure.Data;

namespace RestaurantPOS.Infrastructure.Repositories;

public class OrderRepository : BaseRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    public async Task<Order?> GetWithDetailsAsync(Guid id, CancellationToken ct = default)
        => await DbSet
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .Include(o => o.Taxes)
            .Include(o => o.Payments)
            .Include(o => o.Customer)
            .Include(o => o.CreatedByUser)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Order>> GetByTerminalAsync(string terminalId, CancellationToken ct = default)
        => await DbSet.Where(o => o.TerminalId == terminalId)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Order>> GetByStatusAsync(OrderStatus status, CancellationToken ct = default)
        => await DbSet.Where(o => o.Status == status)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Order>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        => await DbSet.Where(o => o.CreatedAt >= from && o.CreatedAt <= to)
            .Include(o => o.Items)
            .Include(o => o.Payments)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<string> GenerateOrderNumberAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var count = await DbSet.CountAsync(o => o.OrderNumber.StartsWith($"ORD-{today}"), ct);
        return $"ORD-{today}-{(count + 1):D4}";
    }
}
