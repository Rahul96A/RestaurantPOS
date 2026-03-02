using RestaurantPOS.Application.DTOs.Billing;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Common.Exceptions;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Interfaces;
using RestaurantPOS.Domain.Interfaces.Repositories;

namespace RestaurantPOS.Application.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMenuRepository _menuRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IOrderRepository orderRepository, IMenuRepository menuRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _menuRepository = menuRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, Guid userId, CancellationToken ct = default)
    {
        var orderNumber = await _orderRepository.GenerateOrderNumberAsync(ct);

        var order = new Order
        {
            OrderNumber = orderNumber,
            TerminalId = request.TerminalId,
            OrderType = request.OrderType,
            TableNumber = request.TableNumber,
            GuestCount = request.GuestCount,
            CustomerId = request.CustomerId,
            CreatedByUserId = userId,
            Notes = request.Notes,
            Status = OrderStatus.Draft
        };

        foreach (var itemReq in request.Items)
        {
            var menuItem = await _menuRepository.GetByIdAsync(itemReq.MenuItemId, ct)
                ?? throw new EntityNotFoundException("MenuItem", itemReq.MenuItemId);

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                MenuItemId = menuItem.Id,
                ItemName = menuItem.Name,
                Quantity = itemReq.Quantity,
                UnitPrice = menuItem.Price,
                DiscountType = itemReq.DiscountType,
                DiscountValue = itemReq.DiscountValue,
                SpecialInstructions = itemReq.SpecialInstructions,
                ModifiersJson = itemReq.ModifiersJson,
                ModifierTotal = itemReq.ModifierTotal,
                KitchenStation = menuItem.KitchenStation
            };
            orderItem.CalculateLineTotal();
            order.Items.Add(orderItem);
        }

        // Calculate taxes
        var taxableItems = order.Items.GroupBy(i => i.MenuItem?.TaxType ?? TaxType.GST);
        foreach (var group in taxableItems)
        {
            var menuItem = await _menuRepository.GetByIdAsync(group.First().MenuItemId, ct);
            var taxRate = menuItem?.TaxRate ?? 5m;
            var taxableAmount = group.Sum(i => i.LineTotal);

            if (group.Key == TaxType.GST)
            {
                // Split GST into CGST + SGST
                order.Taxes.Add(new OrderTax
                {
                    OrderId = order.Id, TaxType = TaxType.CGST,
                    TaxName = "CGST", TaxRate = taxRate / 2,
                    TaxableAmount = taxableAmount, TaxAmount = taxableAmount * taxRate / 200
                });
                order.Taxes.Add(new OrderTax
                {
                    OrderId = order.Id, TaxType = TaxType.SGST,
                    TaxName = "SGST", TaxRate = taxRate / 2,
                    TaxableAmount = taxableAmount, TaxAmount = taxableAmount * taxRate / 200
                });
            }
            else
            {
                order.Taxes.Add(new OrderTax
                {
                    OrderId = order.Id, TaxType = group.Key,
                    TaxName = group.Key.ToString(), TaxRate = taxRate,
                    TaxableAmount = taxableAmount, TaxAmount = taxableAmount * taxRate / 100
                });
            }
        }

        order.RecalculateTotals();
        await _orderRepository.AddAsync(order, ct);

        return await GetOrderAsync(order.Id, ct);
    }

    public async Task<OrderDto> GetOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetWithDetailsAsync(id, ct)
            ?? throw new EntityNotFoundException("Order", id);
        return MapToDto(order);
    }

    public async Task<List<OrderDto>> GetOrdersByTerminalAsync(string terminalId, CancellationToken ct = default)
    {
        var orders = await _orderRepository.GetByTerminalAsync(terminalId, ct);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<List<OrderDto>> GetOrdersByStatusAsync(OrderStatus status, CancellationToken ct = default)
    {
        var orders = await _orderRepository.GetByStatusAsync(status, ct);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<List<OrderDto>> GetOrdersByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var orders = await _orderRepository.GetByDateRangeAsync(from, to, ct);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto> ConfirmOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetWithDetailsAsync(id, ct)
            ?? throw new EntityNotFoundException("Order", id);
        order.Confirm();
        await _orderRepository.UpdateAsync(order, ct);
        return MapToDto(order);
    }

    public async Task<OrderDto> CancelOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetWithDetailsAsync(id, ct)
            ?? throw new EntityNotFoundException("Order", id);
        order.Cancel();
        await _orderRepository.UpdateAsync(order, ct);
        return MapToDto(order);
    }

    public async Task<OrderDto> CompleteOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetWithDetailsAsync(id, ct)
            ?? throw new EntityNotFoundException("Order", id);
        order.MarkCompleted();
        await _orderRepository.UpdateAsync(order, ct);
        return MapToDto(order);
    }

    public async Task<OrderDto> AddPaymentAsync(Guid orderId, AddPaymentRequest request, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetWithDetailsAsync(orderId, ct)
            ?? throw new EntityNotFoundException("Order", orderId);

        var payment = new Payment
        {
            OrderId = orderId,
            Method = request.Method,
            Amount = request.Amount,
            TransactionReference = request.TransactionReference
        };
        order.Payments.Add(payment);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToDto(order);
    }

    private static OrderDto MapToDto(Order order) => new(
        order.Id, order.OrderNumber, order.TerminalId, order.OrderType,
        order.Status, order.TableNumber, order.GuestCount,
        order.SubTotal, order.TaxAmount, order.DiscountAmount, order.GrandTotal,
        order.Currency, order.Notes, order.CreatedAt,
        order.Customer?.Name, order.CreatedByUser?.FullName ?? string.Empty,
        order.Items.Select(i => new OrderItemDto(
            i.Id, i.MenuItemId, i.ItemName, i.Quantity, i.UnitPrice, i.LineTotal,
            i.DiscountType, i.DiscountValue, i.DiscountAmount,
            i.SpecialInstructions, i.ModifiersJson, i.ModifierTotal)).ToList(),
        order.Taxes.Select(t => new OrderTaxDto(t.Id, t.TaxType, t.TaxName, t.TaxRate, t.TaxableAmount, t.TaxAmount)).ToList(),
        order.Payments.Select(p => new PaymentDto(p.Id, p.Method, p.Amount, p.Currency, p.TransactionReference, p.PaidAt)).ToList());
}
