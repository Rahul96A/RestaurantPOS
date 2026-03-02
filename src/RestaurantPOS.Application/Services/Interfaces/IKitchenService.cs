using RestaurantPOS.Application.DTOs.Kitchen;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.Services.Interfaces;

public interface IKitchenService
{
    Task<KotDto> CreateKotAsync(Guid orderId, CancellationToken ct = default);
    Task<List<KotDto>> GetActiveKotsAsync(CancellationToken ct = default);
    Task<List<KotDto>> GetKotsByStationAsync(string station, CancellationToken ct = default);
    Task<KotDto> UpdateKotStatusAsync(Guid kotId, KotStatus status, CancellationToken ct = default);
    Task<KotDto> UpdateKotItemStatusAsync(Guid kotId, Guid itemId, KotStatus status, CancellationToken ct = default);
}
