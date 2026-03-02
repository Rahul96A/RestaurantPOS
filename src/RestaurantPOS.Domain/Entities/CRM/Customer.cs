using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Billing;

namespace RestaurantPOS.Domain.Entities.CRM;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public LoyaltyTier Tier { get; set; } = LoyaltyTier.Bronze;
    public int LoyaltyPoints { get; set; }
    public decimal TotalSpent { get; set; }
    public int VisitCount { get; set; }
    public DateTime? LastVisitAt { get; set; }

    // Navigation
    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<LoyaltyTransaction> LoyaltyTransactions { get; set; } = [];

    public void AddPoints(int points)
    {
        LoyaltyPoints += points;
        UpdateTier();
    }

    public void RedeemPoints(int points)
    {
        if (LoyaltyPoints < points)
            throw new Common.Exceptions.InsufficientLoyaltyPointsException(LoyaltyPoints, points);
        LoyaltyPoints -= points;
    }

    private void UpdateTier()
    {
        Tier = TotalSpent switch
        {
            >= 100000 => LoyaltyTier.Platinum,
            >= 50000 => LoyaltyTier.Gold,
            >= 20000 => LoyaltyTier.Silver,
            _ => LoyaltyTier.Bronze
        };
    }
}
