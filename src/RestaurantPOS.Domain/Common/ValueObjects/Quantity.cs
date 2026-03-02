namespace RestaurantPOS.Domain.Common.ValueObjects;

public sealed record Quantity
{
    public decimal Value { get; init; }
    public string Unit { get; init; } = "pcs";

    public Quantity() { }

    public Quantity(decimal value, string unit = "pcs")
    {
        if (value < 0) throw new ArgumentException("Quantity cannot be negative.", nameof(value));
        Value = value;
        Unit = unit;
    }

    public static Quantity Zero(string unit = "pcs") => new(0, unit);
    public Quantity Add(Quantity other) => new(Value + other.Value, Unit);
    public Quantity Subtract(Quantity other) => new(Value - other.Value, Unit);
    public bool IsLow(decimal threshold) => Value <= threshold;
}
