namespace RestaurantPOS.Domain.Entities.Menu;

public class MenuItemModifierGroup
{
    public Guid MenuItemId { get; set; }
    public Guid ModifierGroupId { get; set; }

    // Navigation
    public MenuItem MenuItem { get; set; } = null!;
    public ModifierGroup ModifierGroup { get; set; } = null!;
}
