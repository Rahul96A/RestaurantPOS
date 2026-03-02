using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Domain.Entities.Menu;

public class MenuItem : BaseEntity
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "INR";
    public TaxType TaxType { get; set; } = TaxType.GST;
    public decimal TaxRate { get; set; } = 5m;
    public bool IsVeg { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsOnlineVisible { get; set; } = true;
    public int SortOrder { get; set; }
    public string? ImageUrl { get; set; }
    public string? KitchenStation { get; set; }
    public int PreparationTimeMinutes { get; set; }

    // Navigation
    public Category Category { get; set; } = null!;
    public ICollection<MenuItemModifierGroup> ModifierGroups { get; set; } = [];
    public ICollection<Recipe> Recipes { get; set; } = [];
}
