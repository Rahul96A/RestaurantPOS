using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Entities.Menu;

namespace RestaurantPOS.Domain.Entities.Inventory;

public class RecipeIngredient : BaseEntity
{
    public Guid RecipeId { get; set; }
    public Guid StockItemId { get; set; }
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "pcs";

    // Navigation
    public Recipe Recipe { get; set; } = null!;
    public StockItem StockItem { get; set; } = null!;
}
