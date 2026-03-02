using RestaurantPOS.Application.DTOs.Menu;

namespace RestaurantPOS.Application.Services.Interfaces;

public interface IMenuService
{
    Task<List<CategoryWithItemsDto>> GetFullMenuAsync(CancellationToken ct = default);
    Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default);
    Task<CategoryDto> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, CancellationToken ct = default);
    Task DeleteCategoryAsync(Guid id, CancellationToken ct = default);

    Task<MenuItemDetailDto> GetMenuItemAsync(Guid id, CancellationToken ct = default);
    Task<List<MenuItemDto>> GetAvailableItemsAsync(CancellationToken ct = default);
    Task<MenuItemDto> CreateMenuItemAsync(CreateMenuItemRequest request, CancellationToken ct = default);
    Task<MenuItemDto> UpdateMenuItemAsync(Guid id, UpdateMenuItemRequest request, CancellationToken ct = default);
    Task DeleteMenuItemAsync(Guid id, CancellationToken ct = default);
    Task ToggleOnlineVisibilityAsync(Guid id, CancellationToken ct = default);

    Task<ModifierGroupDto> CreateModifierGroupAsync(CreateModifierGroupRequest request, CancellationToken ct = default);
    Task<List<ModifierGroupDto>> GetModifierGroupsAsync(CancellationToken ct = default);
}
