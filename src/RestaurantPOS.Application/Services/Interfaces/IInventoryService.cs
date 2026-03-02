using RestaurantPOS.Application.DTOs.Inventory;

namespace RestaurantPOS.Application.Services.Interfaces;

public interface IInventoryService
{
    Task<List<StockItemDto>> GetAllStockItemsAsync(CancellationToken ct = default);
    Task<List<StockItemDto>> GetLowStockItemsAsync(CancellationToken ct = default);
    Task<StockItemDto> CreateStockItemAsync(CreateStockItemRequest request, CancellationToken ct = default);
    Task<StockItemDto> UpdateStockItemAsync(Guid id, UpdateStockItemRequest request, CancellationToken ct = default);
    Task DeleteStockItemAsync(Guid id, CancellationToken ct = default);

    Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken ct = default);
    Task<SupplierDto> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken ct = default);

    Task<PurchaseOrderDto> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken ct = default);
    Task<PurchaseOrderDto> GetPurchaseOrderAsync(Guid id, CancellationToken ct = default);
    Task<PurchaseOrderDto> ReceivePurchaseOrderAsync(Guid id, ReceivePurchaseOrderRequest request, CancellationToken ct = default);

    Task<RecipeCostDto> GetRecipeCostAsync(Guid menuItemId, CancellationToken ct = default);
}
