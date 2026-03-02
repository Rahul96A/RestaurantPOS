using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.OnlineOrders;

namespace RestaurantPOS.Domain.Interfaces.Repositories;

public interface IOnlineOrderRepository : IRepository<OnlineOrder>
{
    Task<OnlineOrder?> GetByExternalIdAsync(string externalId, OnlinePlatform platform, CancellationToken ct = default);
    Task<IReadOnlyList<OnlineOrder>> GetByPlatformAsync(OnlinePlatform platform, CancellationToken ct = default);
    Task<IReadOnlyList<OnlineOrder>> GetByStatusAsync(OnlineOrderStatus status, CancellationToken ct = default);
}
