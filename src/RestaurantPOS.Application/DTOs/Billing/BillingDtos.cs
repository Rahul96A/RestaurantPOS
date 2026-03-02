using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.DTOs.Billing;

public record OrderDto(
    Guid Id, string OrderNumber, string TerminalId, string OrderType,
    OrderStatus Status, string? TableNumber, int? GuestCount,
    decimal SubTotal, decimal TaxAmount, decimal DiscountAmount, decimal GrandTotal,
    string Currency, string? Notes, DateTime CreatedAt,
    string? CustomerName, string CreatedByName,
    List<OrderItemDto> Items, List<OrderTaxDto> Taxes, List<PaymentDto> Payments);

public record OrderItemDto(
    Guid Id, Guid MenuItemId, string ItemName, int Quantity,
    decimal UnitPrice, decimal LineTotal,
    DiscountType? DiscountType, decimal DiscountValue, decimal DiscountAmount,
    string? SpecialInstructions, string? ModifiersJson, decimal ModifierTotal);

public record OrderTaxDto(Guid Id, TaxType TaxType, string TaxName, decimal TaxRate, decimal TaxableAmount, decimal TaxAmount);

public record PaymentDto(Guid Id, PaymentMethod Method, decimal Amount, string Currency, string? TransactionReference, DateTime PaidAt);

public record CreateOrderRequest(
    string TerminalId, string OrderType, string? TableNumber, int? GuestCount,
    Guid? CustomerId, string? Notes, List<CreateOrderItemRequest> Items);

public record CreateOrderItemRequest(
    Guid MenuItemId, int Quantity, DiscountType? DiscountType, decimal DiscountValue,
    string? SpecialInstructions, string? ModifiersJson, decimal ModifierTotal);

public record AddPaymentRequest(PaymentMethod Method, decimal Amount, string? TransactionReference);

public record SplitBillRequest(List<SplitBillPart> Parts);

public record SplitBillPart(List<Guid> ItemIds, AddPaymentRequest Payment);
