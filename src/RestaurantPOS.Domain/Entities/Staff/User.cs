using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Domain.Entities.Staff;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    // Navigation
    public ICollection<AuditLog> AuditLogs { get; set; } = [];
    public ICollection<UserSession> Sessions { get; set; } = [];
}
