using RestaurantPOS.Application.DTOs.Menu;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Exceptions;
using RestaurantPOS.Domain.Entities.Menu;
using RestaurantPOS.Domain.Interfaces;
using RestaurantPOS.Domain.Interfaces.Repositories;

namespace RestaurantPOS.Application.Services.Implementations;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MenuService(IMenuRepository menuRepository, ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _menuRepository = menuRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CategoryWithItemsDto>> GetFullMenuAsync(CancellationToken ct = default)
    {
        var categories = await _categoryRepository.GetWithItemsAsync(ct);
        return categories.Select(c => new CategoryWithItemsDto(
            c.Id, c.Name, c.Description, c.SortOrder, c.IsActive,
            c.Items.Select(MapItemToDto).ToList())).ToList();
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default)
    {
        var categories = await _categoryRepository.GetAllAsync(ct);
        return categories.Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.SortOrder, c.IsActive, c.ImageUrl)).ToList();
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        var category = new Category
        {
            Name = request.Name, Description = request.Description,
            SortOrder = request.SortOrder, ImageUrl = request.ImageUrl
        };
        await _categoryRepository.AddAsync(category, ct);
        return new CategoryDto(category.Id, category.Name, category.Description, category.SortOrder, category.IsActive, category.ImageUrl);
    }

    public async Task<CategoryDto> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, CancellationToken ct = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("Category", id);
        category.Name = request.Name;
        category.Description = request.Description;
        category.SortOrder = request.SortOrder;
        category.IsActive = request.IsActive;
        category.ImageUrl = request.ImageUrl;
        await _categoryRepository.UpdateAsync(category, ct);
        return new CategoryDto(category.Id, category.Name, category.Description, category.SortOrder, category.IsActive, category.ImageUrl);
    }

    public async Task DeleteCategoryAsync(Guid id, CancellationToken ct = default)
        => await _categoryRepository.DeleteAsync(id, ct);

    public async Task<MenuItemDetailDto> GetMenuItemAsync(Guid id, CancellationToken ct = default)
    {
        var item = await _menuRepository.GetWithModifiersAsync(id, ct)
            ?? throw new EntityNotFoundException("MenuItem", id);
        return new MenuItemDetailDto(
            item.Id, item.CategoryId, item.Category?.Name ?? string.Empty,
            item.Name, item.Description, item.Sku, item.Price, item.Currency,
            item.TaxType, item.TaxRate, item.IsVeg, item.IsAvailable, item.IsOnlineVisible,
            item.SortOrder, item.ImageUrl, item.KitchenStation, item.PreparationTimeMinutes,
            item.ModifierGroups.Select(mg => MapModifierGroupToDto(mg.ModifierGroup)).ToList());
    }

    public async Task<List<MenuItemDto>> GetAvailableItemsAsync(CancellationToken ct = default)
    {
        var items = await _menuRepository.GetAvailableItemsAsync(ct);
        return items.Select(MapItemToDto).ToList();
    }

    public async Task<MenuItemDto> CreateMenuItemAsync(CreateMenuItemRequest request, CancellationToken ct = default)
    {
        var item = new MenuItem
        {
            CategoryId = request.CategoryId, Name = request.Name, Description = request.Description,
            Sku = request.Sku, Price = request.Price, TaxType = request.TaxType, TaxRate = request.TaxRate,
            IsVeg = request.IsVeg, IsOnlineVisible = request.IsOnlineVisible, SortOrder = request.SortOrder,
            ImageUrl = request.ImageUrl, KitchenStation = request.KitchenStation,
            PreparationTimeMinutes = request.PreparationTimeMinutes
        };

        if (request.ModifierGroupIds?.Any() == true)
        {
            foreach (var groupId in request.ModifierGroupIds)
                item.ModifierGroups.Add(new MenuItemModifierGroup { MenuItemId = item.Id, ModifierGroupId = groupId });
        }

        await _menuRepository.AddAsync(item, ct);
        return MapItemToDto(item);
    }

    public async Task<MenuItemDto> UpdateMenuItemAsync(Guid id, UpdateMenuItemRequest request, CancellationToken ct = default)
    {
        var item = await _menuRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("MenuItem", id);
        item.CategoryId = request.CategoryId;
        item.Name = request.Name;
        item.Description = request.Description;
        item.Price = request.Price;
        item.TaxType = request.TaxType;
        item.TaxRate = request.TaxRate;
        item.IsVeg = request.IsVeg;
        item.IsAvailable = request.IsAvailable;
        item.IsOnlineVisible = request.IsOnlineVisible;
        item.SortOrder = request.SortOrder;
        item.ImageUrl = request.ImageUrl;
        item.KitchenStation = request.KitchenStation;
        item.PreparationTimeMinutes = request.PreparationTimeMinutes;
        await _menuRepository.UpdateAsync(item, ct);
        return MapItemToDto(item);
    }

    public async Task DeleteMenuItemAsync(Guid id, CancellationToken ct = default)
        => await _menuRepository.DeleteAsync(id, ct);

    public async Task ToggleOnlineVisibilityAsync(Guid id, CancellationToken ct = default)
    {
        var item = await _menuRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("MenuItem", id);
        item.IsOnlineVisible = !item.IsOnlineVisible;
        await _menuRepository.UpdateAsync(item, ct);
    }

    public async Task<ModifierGroupDto> CreateModifierGroupAsync(CreateModifierGroupRequest request, CancellationToken ct = default)
    {
        var group = new ModifierGroup
        {
            Name = request.Name, MinSelection = request.MinSelection,
            MaxSelection = request.MaxSelection, IsRequired = request.IsRequired
        };
        foreach (var mod in request.Modifiers)
            group.Modifiers.Add(new Modifier { Name = mod.Name, PriceAdjustment = mod.PriceAdjustment, IsDefault = mod.IsDefault, SortOrder = mod.SortOrder });

        await _unitOfWork.SaveChangesAsync(ct);
        return MapModifierGroupToDto(group);
    }

    public async Task<List<ModifierGroupDto>> GetModifierGroupsAsync(CancellationToken ct = default)
    {
        // Simple implementation - would use a dedicated repo in production
        return [];
    }

    private static MenuItemDto MapItemToDto(MenuItem item) => new(
        item.Id, item.CategoryId, item.Name, item.Description, item.Sku,
        item.Price, item.Currency, item.TaxType, item.TaxRate,
        item.IsVeg, item.IsAvailable, item.IsOnlineVisible, item.SortOrder,
        item.ImageUrl, item.KitchenStation, item.PreparationTimeMinutes);

    private static ModifierGroupDto MapModifierGroupToDto(ModifierGroup group) => new(
        group.Id, group.Name, group.MinSelection, group.MaxSelection, group.IsRequired,
        group.Modifiers.Select(m => new ModifierDto(m.Id, m.Name, m.PriceAdjustment, m.IsDefault, m.SortOrder)).ToList());
}
