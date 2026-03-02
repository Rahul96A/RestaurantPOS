using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Staff;

public class UserSession : BaseEntity
{
    public Guid UserId { get; set; }
    public string TerminalId { get; set; } = string.Empty;
    public DateTime LoginAt { get; set; } = DateTime.UtcNow;
    public DateTime? LogoutAt { get; set; }
    public bool IsActive { get; set; } = true;
    public string? IpAddress { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}
