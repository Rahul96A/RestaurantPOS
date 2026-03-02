using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.DTOs.Menu;

public record CategoryDto(Guid Id, string Name, string? Description, int SortOrder, bool IsActive, string? ImageUrl);

public record CategoryWithItemsDto(Guid Id, string Name, string? Description, int SortOrder, bool IsActive, List<MenuItemDto> Items);

public record CreateCategoryRequest(string Name, string? Description, int SortOrder, string? ImageUrl);

public record UpdateCategoryRequest(string Name, string? Description, int SortOrder, bool IsActive, string? ImageUrl);

public record MenuItemDto(
    Guid Id, Guid CategoryId, string Name, string? Description, string Sku,
    decimal Price, string Currency, TaxType TaxType, decimal TaxRate,
    bool IsVeg, bool IsAvailable, bool IsOnlineVisible, int SortOrder,
    string? ImageUrl, string? KitchenStation, int PreparationTimeMinutes);

public record MenuItemDetailDto(
    Guid Id, Guid CategoryId, string CategoryName, string Name, string? Description, string Sku,
    decimal Price, string Currency, TaxType TaxType, decimal TaxRate,
    bool IsVeg, bool IsAvailable, bool IsOnlineVisible, int SortOrder,
    string? ImageUrl, string? KitchenStation, int PreparationTimeMinutes,
    List<ModifierGroupDto> ModifierGroups);

public record CreateMenuItemRequest(
    Guid CategoryId, string Name, string? Description, string Sku,
    decimal Price, TaxType TaxType, decimal TaxRate, bool IsVeg,
    bool IsOnlineVisible, int SortOrder, string? ImageUrl,
    string? KitchenStation, int PreparationTimeMinutes,
    List<Guid>? ModifierGroupIds);

public record UpdateMenuItemRequest(
    Guid CategoryId, string Name, string? Description,
    decimal Price, TaxType TaxType, decimal TaxRate, bool IsVeg,
    bool IsAvailable, bool IsOnlineVisible, int SortOrder,
    string? ImageUrl, string? KitchenStation, int PreparationTimeMinutes,
    List<Guid>? ModifierGroupIds);

public record ModifierGroupDto(Guid Id, string Name, int MinSelection, int MaxSelection, bool IsRequired, List<ModifierDto> Modifiers);

public record ModifierDto(Guid Id, string Name, decimal PriceAdjustment, bool IsDefault, int SortOrder);

public record CreateModifierGroupRequest(string Name, int MinSelection, int MaxSelection, bool IsRequired, List<CreateModifierRequest> Modifiers);

public record CreateModifierRequest(string Name, decimal PriceAdjustment, bool IsDefault, int SortOrder);
