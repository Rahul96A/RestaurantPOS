using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Inventory;

public class StockItem : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Unit { get; set; } = "pcs";
    public decimal CurrentStock { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal CostPerUnit { get; set; }
    public string Currency { get; set; } = "INR";
    public Guid? SupplierId { get; set; }
    public bool IsLowStock => CurrentStock <= MinimumStock;

    // Navigation
    public Supplier? Supplier { get; set; }
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = [];
    public ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = [];

    public void Deduct(decimal quantity)
    {
        if (CurrentStock < quantity)
            throw new Common.Exceptions.InsufficientStockException(Name, CurrentStock, quantity);
        CurrentStock -= quantity;
    }

    public void Restock(decimal quantity)
    {
        CurrentStock += quantity;
    }
}
