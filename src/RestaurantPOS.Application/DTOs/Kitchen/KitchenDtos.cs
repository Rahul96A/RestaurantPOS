using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.DTOs.Kitchen;

public record KotDto(
    Guid Id, string KotNumber, Guid OrderId, string? OrderNumber,
    KotStatus Status, string? Station, string? Notes,
    int EstimatedMinutes, DateTime CreatedAt,
    DateTime? AcceptedAt, DateTime? ReadyAt, DateTime? ServedAt,
    List<KotItemDto> Items);

public record KotItemDto(Guid Id, Guid MenuItemId, string ItemName, int Quantity, string? Modifiers, string? SpecialInstructions, KotStatus Status);

public record UpdateKotStatusRequest(KotStatus Status);
