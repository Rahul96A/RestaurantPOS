using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Common.Exceptions;
using RestaurantPOS.Domain.Entities.CRM;
using RestaurantPOS.Domain.Entities.Staff;

namespace RestaurantPOS.Domain.Entities.Billing;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public string TerminalId { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? TableNumber { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Draft;
    public string OrderType { get; set; } = "DineIn"; // DineIn, TakeAway, Delivery
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public string Currency { get; set; } = "INR";
    public string? Notes { get; set; }
    public int? GuestCount { get; set; }

    // Navigation
    public Customer? Customer { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = [];
    public ICollection<OrderTax> Taxes { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];

    public void Confirm()
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOrderStateException(Status.ToString(), "Confirm");
        Status = OrderStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
            throw new InvalidOrderStateException(Status.ToString(), "Cancel");
        Status = OrderStatus.Cancelled;
    }

    public void MarkCompleted()
    {
        if (Status is OrderStatus.Cancelled or OrderStatus.Completed)
            throw new InvalidOrderStateException(Status.ToString(), "Complete");
        Status = OrderStatus.Completed;
    }

    public void RecalculateTotals()
    {
        SubTotal = Items.Sum(i => i.LineTotal);
        TaxAmount = Taxes.Sum(t => t.TaxAmount);
        GrandTotal = SubTotal + TaxAmount - DiscountAmount;
    }
}
