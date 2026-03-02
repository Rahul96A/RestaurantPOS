using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Inventory;

public class PurchaseOrderItem : BaseEntity
{
    public Guid PurchaseOrderId { get; set; }
    public Guid StockItemId { get; set; }
    public decimal OrderedQuantity { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string Unit { get; set; } = "pcs";

    // Navigation
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public StockItem StockItem { get; set; } = null!;

    public void CalculateTotal()
    {
        TotalPrice = UnitPrice * OrderedQuantity;
    }
}
