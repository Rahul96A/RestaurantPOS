using RestaurantPOS.Application.DTOs.Billing;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.Services.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, Guid userId, CancellationToken ct = default);
    Task<OrderDto> GetOrderAsync(Guid id, CancellationToken ct = default);
    Task<List<OrderDto>> GetOrdersByTerminalAsync(string terminalId, CancellationToken ct = default);
    Task<List<OrderDto>> GetOrdersByStatusAsync(OrderStatus status, CancellationToken ct = default);
    Task<List<OrderDto>> GetOrdersByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<OrderDto> ConfirmOrderAsync(Guid id, CancellationToken ct = default);
    Task<OrderDto> CancelOrderAsync(Guid id, CancellationToken ct = default);
    Task<OrderDto> CompleteOrderAsync(Guid id, CancellationToken ct = default);
    Task<OrderDto> AddPaymentAsync(Guid orderId, AddPaymentRequest request, CancellationToken ct = default);
}
