using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Menu;

public class Modifier : BaseEntity
{
    public Guid ModifierGroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceAdjustment { get; set; }
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }

    // Navigation
    public ModifierGroup ModifierGroup { get; set; } = null!;
}
