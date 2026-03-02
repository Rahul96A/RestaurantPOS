using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Domain.Entities.Billing;

public class OrderTax : BaseEntity
{
    public Guid OrderId { get; set; }
    public TaxType TaxType { get; set; }
    public string TaxName { get; set; } = string.Empty;
    public decimal TaxRate { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal TaxAmount { get; set; }

    // Navigation
    public Order Order { get; set; } = null!;
}
