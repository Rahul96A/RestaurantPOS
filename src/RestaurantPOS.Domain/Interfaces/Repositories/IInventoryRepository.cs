using RestaurantPOS.Domain.Entities.Inventory;

namespace RestaurantPOS.Domain.Interfaces.Repositories;

public interface IStockItemRepository : IRepository<StockItem>
{
    Task<IReadOnlyList<StockItem>> GetLowStockItemsAsync(CancellationToken ct = default);
    Task<StockItem?> GetBySkuAsync(string sku, CancellationToken ct = default);
}

public interface ISupplierRepository : IRepository<Supplier>
{
    Task<IReadOnlyList<Supplier>> GetActiveAsync(CancellationToken ct = default);
}

public interface IPurchaseOrderRepository : IRepository<PurchaseOrder>
{
    Task<PurchaseOrder?> GetWithItemsAsync(Guid id, CancellationToken ct = default);
    Task<string> GeneratePoNumberAsync(CancellationToken ct = default);
}
