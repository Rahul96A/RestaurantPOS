using RestaurantPOS.Domain.Entities.Menu;

namespace RestaurantPOS.Domain.Interfaces.Repositories;

public interface IMenuRepository : IRepository<MenuItem>
{
    Task<IReadOnlyList<MenuItem>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default);
    Task<IReadOnlyList<MenuItem>> GetAvailableItemsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MenuItem>> GetOnlineVisibleItemsAsync(CancellationToken ct = default);
    Task<MenuItem?> GetWithModifiersAsync(Guid id, CancellationToken ct = default);
    Task UpdateAvailabilityFromStockAsync(CancellationToken ct = default);
}

public interface ICategoryRepository : IRepository<Category>
{
    Task<IReadOnlyList<Category>> GetWithItemsAsync(CancellationToken ct = default);
}
