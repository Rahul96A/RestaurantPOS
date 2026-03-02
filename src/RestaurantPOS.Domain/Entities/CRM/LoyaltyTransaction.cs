using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.CRM;

public class LoyaltyTransaction : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid? OrderId { get; set; }
    public string TransactionType { get; set; } = string.Empty; // Earn, Redeem, Adjustment
    public int Points { get; set; }
    public int BalanceAfter { get; set; }
    public string? Reason { get; set; }
    public Guid? AdjustedByUserId { get; set; }

    // Navigation
    public Customer Customer { get; set; } = null!;
}
