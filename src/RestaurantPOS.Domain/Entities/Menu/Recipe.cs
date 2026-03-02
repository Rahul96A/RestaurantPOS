using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Entities.Inventory;

namespace RestaurantPOS.Domain.Entities.Menu;

public class Recipe : BaseEntity
{
    public Guid MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal YieldQuantity { get; set; } = 1;
    public string YieldUnit { get; set; } = "portion";

    // Navigation
    public MenuItem MenuItem { get; set; } = null!;
    public ICollection<RecipeIngredient> Ingredients { get; set; } = [];

    public decimal CalculateCost()
    {
        return Ingredients.Sum(i => i.Quantity * (i.StockItem?.CostPerUnit ?? 0));
    }
}
