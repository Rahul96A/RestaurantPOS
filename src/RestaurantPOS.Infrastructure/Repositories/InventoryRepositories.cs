using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Entities.Inventory;
using RestaurantPOS.Domain.Interfaces.Repositories;
using RestaurantPOS.Infrastructure.Data;

namespace RestaurantPOS.Infrastructure.Repositories;

public class StockItemRepository : BaseRepository<StockItem>, IStockItemRepository
{
    public StockItemRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<StockItem>> GetLowStockItemsAsync(CancellationToken ct = default)
        => await DbSet.Where(s => s.CurrentStock <= s.MinimumStock)
            .Include(s => s.Supplier)
            .ToListAsync(ct);

    public async Task<StockItem?> GetBySkuAsync(string sku, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(s => s.Sku == sku, ct);
}

public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Supplier>> GetActiveAsync(CancellationToken ct = default)
        => await DbSet.Where(s => s.IsActive).ToListAsync(ct);
}

public class PurchaseOrderRepository : BaseRepository<PurchaseOrder>, IPurchaseOrderRepository
{
    public PurchaseOrderRepository(AppDbContext context) : base(context) { }

    public async Task<PurchaseOrder?> GetWithItemsAsync(Guid id, CancellationToken ct = default)
        => await DbSet
            .Include(p => p.Items).ThenInclude(i => i.StockItem)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<string> GeneratePoNumberAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var count = await DbSet.CountAsync(p => p.PoNumber.StartsWith($"PO-{today}"), ct);
        return $"PO-{today}-{(count + 1):D4}";
    }
}
