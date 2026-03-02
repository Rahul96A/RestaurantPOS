using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Staff;

public class AuditLog : BaseEntity
{
    public Guid UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}
