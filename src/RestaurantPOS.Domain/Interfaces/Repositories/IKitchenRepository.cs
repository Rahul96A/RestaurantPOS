using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Kitchen;

namespace RestaurantPOS.Domain.Interfaces.Repositories;

public interface IKitchenRepository : IRepository<KitchenOrderTicket>
{
    Task<IReadOnlyList<KitchenOrderTicket>> GetActiveKotsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<KitchenOrderTicket>> GetByStationAsync(string station, CancellationToken ct = default);
    Task<IReadOnlyList<KitchenOrderTicket>> GetByStatusAsync(KotStatus status, CancellationToken ct = default);
    Task<string> GenerateKotNumberAsync(CancellationToken ct = default);
}
