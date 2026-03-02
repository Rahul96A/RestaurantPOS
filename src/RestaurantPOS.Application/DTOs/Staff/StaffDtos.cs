using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.DTOs.Staff;

public record StaffUserDto(Guid Id, string Username, string FullName, string Email, string Phone, UserRole Role, bool IsActive, DateTime? LastLoginAt);

public record CreateUserRequest(string Username, string FullName, string Email, string Phone, string Password, UserRole Role);

public record UpdateUserRequest(string FullName, string Email, string Phone, UserRole Role, bool IsActive);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public record AuditLogDto(Guid Id, Guid UserId, string UserName, string Action, string EntityType, Guid? EntityId, string? IpAddress, DateTime CreatedAt);
