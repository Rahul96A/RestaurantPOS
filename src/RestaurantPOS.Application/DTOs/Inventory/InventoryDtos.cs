using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.DTOs.Inventory;

public record StockItemDto(
    Guid Id, string Name, string Sku, string Unit,
    decimal CurrentStock, decimal MinimumStock, decimal CostPerUnit,
    string Currency, bool IsLowStock, string? SupplierName);

public record CreateStockItemRequest(
    string Name, string Sku, string Unit,
    decimal CurrentStock, decimal MinimumStock, decimal CostPerUnit,
    Guid? SupplierId);

public record UpdateStockItemRequest(
    string Name, string Unit,
    decimal MinimumStock, decimal CostPerUnit, Guid? SupplierId);

public record SupplierDto(Guid Id, string Name, string ContactPerson, string Email, string Phone, string? Address, string? GstNumber, bool IsActive);

public record CreateSupplierRequest(string Name, string ContactPerson, string Email, string Phone, string? Address, string? GstNumber);

public record PurchaseOrderDto(
    Guid Id, string PoNumber, Guid SupplierId, string SupplierName,
    PurchaseOrderStatus Status, decimal TotalAmount, string Currency,
    DateTime? ExpectedDeliveryDate, string? Notes, DateTime CreatedAt,
    List<PurchaseOrderItemDto> Items);

public record PurchaseOrderItemDto(Guid Id, Guid StockItemId, string StockItemName, decimal OrderedQuantity, decimal ReceivedQuantity, decimal UnitPrice, decimal TotalPrice, string Unit);

public record CreatePurchaseOrderRequest(
    Guid SupplierId, DateTime? ExpectedDeliveryDate, string? Notes,
    List<CreatePurchaseOrderItemRequest> Items);

public record CreatePurchaseOrderItemRequest(Guid StockItemId, decimal OrderedQuantity, decimal UnitPrice, string Unit);

public record ReceivePurchaseOrderRequest(List<ReceiveItemRequest> Items);

public record ReceiveItemRequest(Guid PurchaseOrderItemId, decimal ReceivedQuantity);

public record RecipeCostDto(Guid MenuItemId, string MenuItemName, decimal TotalCost, List<IngredientCostDto> Ingredients);

public record IngredientCostDto(string StockItemName, decimal Quantity, string Unit, decimal CostPerUnit, decimal TotalCost);
