using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Menu;

public class ModifierGroup : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int MinSelection { get; set; }
    public int MaxSelection { get; set; } = 1;
    public bool IsRequired { get; set; }

    // Navigation
    public ICollection<Modifier> Modifiers { get; set; } = [];
    public ICollection<MenuItemModifierGroup> MenuItems { get; set; } = [];
}
