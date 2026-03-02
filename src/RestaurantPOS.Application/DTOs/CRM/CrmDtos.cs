using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.DTOs.CRM;

public record CustomerDto(
    Guid Id, string Name, string Phone, string? Email,
    DateTime? DateOfBirth, string? Address, LoyaltyTier Tier,
    int LoyaltyPoints, decimal TotalSpent, int VisitCount, DateTime? LastVisitAt);

public record CustomerDetailDto(
    Guid Id, string Name, string Phone, string? Email,
    DateTime? DateOfBirth, string? Address, LoyaltyTier Tier,
    int LoyaltyPoints, decimal TotalSpent, int VisitCount, DateTime? LastVisitAt,
    List<LoyaltyTransactionDto> RecentTransactions);

public record CreateCustomerRequest(string Name, string Phone, string? Email, DateTime? DateOfBirth, string? Address);

public record UpdateCustomerRequest(string Name, string? Email, DateTime? DateOfBirth, string? Address);

public record LoyaltyTransactionDto(
    Guid Id, string TransactionType, int Points, int BalanceAfter,
    string? Reason, DateTime CreatedAt);

public record AdjustPointsRequest(int Points, string Reason);
