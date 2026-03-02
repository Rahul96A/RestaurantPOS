using RestaurantPOS.Application.DTOs.Kitchen;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Common.Exceptions;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Interfaces;
using RestaurantPOS.Domain.Interfaces.Repositories;

namespace RestaurantPOS.Application.Services.Implementations;

public class KitchenService : IKitchenService
{
    private readonly IKitchenRepository _kitchenRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public KitchenService(IKitchenRepository kitchenRepository, IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _kitchenRepository = kitchenRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<KotDto> CreateKotAsync(Guid orderId, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetWithDetailsAsync(orderId, ct)
            ?? throw new EntityNotFoundException("Order", orderId);

        var kotNumber = await _kitchenRepository.GenerateKotNumberAsync(ct);
        var kot = new KitchenOrderTicket
        {
            KotNumber = kotNumber,
            OrderId = orderId,
            Station = order.Items.FirstOrDefault()?.KitchenStation,
            EstimatedMinutes = order.Items.Max(i => i.MenuItem?.PreparationTimeMinutes ?? 15)
        };

        foreach (var item in order.Items)
        {
            kot.Items.Add(new KotItem
            {
                KitchenOrderTicketId = kot.Id,
                MenuItemId = item.MenuItemId,
                ItemName = item.ItemName,
                Quantity = item.Quantity,
                Modifiers = item.ModifiersJson,
                SpecialInstructions = item.SpecialInstructions
            });
        }

        await _kitchenRepository.AddAsync(kot, ct);
        return MapToDto(kot, order.OrderNumber);
    }

    public async Task<List<KotDto>> GetActiveKotsAsync(CancellationToken ct = default)
    {
        var kots = await _kitchenRepository.GetActiveKotsAsync(ct);
        return kots.Select(k => MapToDto(k, k.Order?.OrderNumber)).ToList();
    }

    public async Task<List<KotDto>> GetKotsByStationAsync(string station, CancellationToken ct = default)
    {
        var kots = await _kitchenRepository.GetByStationAsync(station, ct);
        return kots.Select(k => MapToDto(k, k.Order?.OrderNumber)).ToList();
    }

    public async Task<KotDto> UpdateKotStatusAsync(Guid kotId, KotStatus status, CancellationToken ct = default)
    {
        var kot = await _kitchenRepository.GetByIdAsync(kotId, ct)
            ?? throw new EntityNotFoundException("KOT", kotId);

        switch (status)
        {
            case KotStatus.Preparing: kot.MarkPreparing(); break;
            case KotStatus.Ready: kot.MarkReady(); break;
            case KotStatus.Served: kot.MarkServed(); break;
            case KotStatus.Cancelled: kot.Status = KotStatus.Cancelled; break;
            default: break;
        }

        await _kitchenRepository.UpdateAsync(kot, ct);
        return MapToDto(kot, null);
    }

    public async Task<KotDto> UpdateKotItemStatusAsync(Guid kotId, Guid itemId, KotStatus status, CancellationToken ct = default)
    {
        var kot = await _kitchenRepository.GetByIdAsync(kotId, ct)
            ?? throw new EntityNotFoundException("KOT", kotId);

        var item = kot.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new EntityNotFoundException("KotItem", itemId);
        item.Status = status;

        await _unitOfWork.SaveChangesAsync(ct);
        return MapToDto(kot, null);
    }

    private static KotDto MapToDto(KitchenOrderTicket kot, string? orderNumber) => new(
        kot.Id, kot.KotNumber, kot.OrderId, orderNumber,
        kot.Status, kot.Station, kot.Notes, kot.EstimatedMinutes, kot.CreatedAt,
        kot.AcceptedAt, kot.ReadyAt, kot.ServedAt,
        kot.Items.Select(i => new KotItemDto(
            i.Id, i.MenuItemId, i.ItemName, i.Quantity,
            i.Modifiers, i.SpecialInstructions, i.Status)).ToList());
}
