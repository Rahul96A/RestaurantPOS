using RestaurantPOS.Application.DTOs.OnlineOrders;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Common.Exceptions;
using RestaurantPOS.Domain.Entities.OnlineOrders;
using RestaurantPOS.Domain.Interfaces;
using RestaurantPOS.Domain.Interfaces.Repositories;

namespace RestaurantPOS.Application.Services.Implementations;

public class OnlineOrderService : IOnlineOrderService
{
    private readonly IOnlineOrderRepository _onlineOrderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OnlineOrderService(IOnlineOrderRepository onlineOrderRepository, IUnitOfWork unitOfWork)
    {
        _onlineOrderRepository = onlineOrderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OnlineOrderDto> IngestWebhookAsync(WebhookPayload payload, CancellationToken ct = default)
    {
        var platform = Enum.Parse<OnlinePlatform>(payload.Platform, ignoreCase: true);

        var existing = await _onlineOrderRepository.GetByExternalIdAsync(payload.ExternalOrderId, platform, ct);
        if (existing is not null)
            return MapToDto(existing);

        var onlineOrder = new OnlineOrder
        {
            ExternalOrderId = payload.ExternalOrderId,
            Platform = platform,
            CustomerName = payload.CustomerName,
            CustomerPhone = payload.CustomerPhone,
            DeliveryAddress = payload.DeliveryAddress,
            OrderTotal = payload.OrderTotal,
            PickupSlot = payload.PickupSlot,
            RawPayload = payload.RawPayload,
            Status = OnlineOrderStatus.Received
        };

        await _onlineOrderRepository.AddAsync(onlineOrder, ct);
        return MapToDto(onlineOrder);
    }

    public async Task<List<OnlineOrderDto>> GetByPlatformAsync(OnlinePlatform platform, CancellationToken ct = default)
    {
        var orders = await _onlineOrderRepository.GetByPlatformAsync(platform, ct);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<List<OnlineOrderDto>> GetByStatusAsync(OnlineOrderStatus status, CancellationToken ct = default)
    {
        var orders = await _onlineOrderRepository.GetByStatusAsync(status, ct);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<OnlineOrderDto> UpdateStatusAsync(Guid id, OnlineOrderStatus status, CancellationToken ct = default)
    {
        var order = await _onlineOrderRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("OnlineOrder", id);

        switch (status)
        {
            case OnlineOrderStatus.Confirmed: order.Confirm(); break;
            case OnlineOrderStatus.Preparing: order.MarkPreparing(); break;
            case OnlineOrderStatus.Dispatched: order.MarkDispatched(); break;
            case OnlineOrderStatus.Delivered: order.MarkDelivered(); break;
            case OnlineOrderStatus.Rejected: order.Reject(); break;
            default: order.Status = status; break;
        }

        await _onlineOrderRepository.UpdateAsync(order, ct);
        return MapToDto(order);
    }

    public async Task<OnlineOrderDto> LinkToOrderAsync(Guid onlineOrderId, Guid posOrderId, CancellationToken ct = default)
    {
        var order = await _onlineOrderRepository.GetByIdAsync(onlineOrderId, ct)
            ?? throw new EntityNotFoundException("OnlineOrder", onlineOrderId);
        order.LinkedOrderId = posOrderId;
        await _onlineOrderRepository.UpdateAsync(order, ct);
        return MapToDto(order);
    }

    private static OnlineOrderDto MapToDto(OnlineOrder o) => new(
        o.Id, o.ExternalOrderId, o.Platform, o.Status,
        o.CustomerName, o.CustomerPhone, o.DeliveryAddress,
        o.OrderTotal, o.Currency, o.PickupSlot, o.DeliveredAt,
        o.LinkedOrderId, o.CreatedAt);
}
