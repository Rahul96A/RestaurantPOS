namespace RestaurantPOS.Domain.Common.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "INR";

    public Money() { }

    public Money(decimal amount, string currency = "INR")
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative.", nameof(amount));
        Amount = Math.Round(amount, 2);
        Currency = currency;
    }

    public static Money Zero(string currency = "INR") => new(0, currency);
    public Money Add(Money other) => new(Amount + other.Amount, Currency);
    public Money Subtract(Money other) => new(Amount - other.Amount, Currency);
    public Money Multiply(decimal factor) => new(Amount * factor, Currency);
    public Money ApplyDiscount(decimal percentage) => new(Amount * (1 - percentage / 100), Currency);
}
