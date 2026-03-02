using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Domain.Entities.Billing;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public string? TransactionReference { get; set; }
    public bool IsSuccessful { get; set; } = true;
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Order Order { get; set; } = null!;
}
