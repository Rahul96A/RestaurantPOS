using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Menu;

namespace RestaurantPOS.Domain.Entities.Billing;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid MenuItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public DiscountType? DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal DiscountAmount { get; set; }
    public string? SpecialInstructions { get; set; }
    public string? ModifiersJson { get; set; } // Serialized selected modifiers
    public decimal ModifierTotal { get; set; }
    public string? KitchenStation { get; set; }

    // Navigation
    public Order Order { get; set; } = null!;
    public MenuItem MenuItem { get; set; } = null!;

    public void CalculateLineTotal()
    {
        var baseTotal = (UnitPrice + ModifierTotal) * Quantity;
        DiscountAmount = DiscountType switch
        {
            Common.Enums.DiscountType.Percentage => baseTotal * DiscountValue / 100,
            Common.Enums.DiscountType.FlatAmount => DiscountValue,
            _ => 0
        };
        LineTotal = baseTotal - DiscountAmount;
    }
}
