using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Entities.Menu;
using RestaurantPOS.Domain.Interfaces.Repositories;
using RestaurantPOS.Infrastructure.Data;

namespace RestaurantPOS.Infrastructure.Repositories;

public class MenuRepository : BaseRepository<MenuItem>, IMenuRepository
{
    public MenuRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<MenuItem>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default)
        => await DbSet.Where(m => m.CategoryId == categoryId)
            .OrderBy(m => m.SortOrder)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<MenuItem>> GetAvailableItemsAsync(CancellationToken ct = default)
        => await DbSet.Where(m => m.IsAvailable)
            .Include(m => m.Category)
            .OrderBy(m => m.Category.SortOrder).ThenBy(m => m.SortOrder)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<MenuItem>> GetOnlineVisibleItemsAsync(CancellationToken ct = default)
        => await DbSet.Where(m => m.IsAvailable && m.IsOnlineVisible)
            .Include(m => m.Category)
            .Include(m => m.ModifierGroups).ThenInclude(mg => mg.ModifierGroup).ThenInclude(g => g.Modifiers)
            .OrderBy(m => m.Category.SortOrder).ThenBy(m => m.SortOrder)
            .ToListAsync(ct);

    public async Task<MenuItem?> GetWithModifiersAsync(Guid id, CancellationToken ct = default)
        => await DbSet
            .Include(m => m.Category)
            .Include(m => m.ModifierGroups).ThenInclude(mg => mg.ModifierGroup).ThenInclude(g => g.Modifiers)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task UpdateAvailabilityFromStockAsync(CancellationToken ct = default)
    {
        var itemsWithRecipes = await DbSet
            .Include(m => m.Recipes).ThenInclude(r => r.Ingredients).ThenInclude(i => i.StockItem)
            .Where(m => m.Recipes.Any())
            .ToListAsync(ct);

        foreach (var item in itemsWithRecipes)
        {
            var hasStock = item.Recipes.All(r =>
                r.Ingredients.All(i => i.StockItem.CurrentStock >= i.Quantity));
            item.IsAvailable = hasStock;
        }

        await Context.SaveChangesAsync(ct);
    }
}

public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Category>> GetWithItemsAsync(CancellationToken ct = default)
        => await DbSet
            .Include(c => c.Items.Where(i => !i.IsDeleted))
            .OrderBy(c => c.SortOrder)
            .ToListAsync(ct);
}
