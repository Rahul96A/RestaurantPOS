using RestaurantPOS.Application.DTOs.Staff;
using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.Services.Interfaces;

public interface IStaffService
{
    Task<List<StaffUserDto>> GetAllUsersAsync(CancellationToken ct = default);
    Task<StaffUserDto> GetUserAsync(Guid id, CancellationToken ct = default);
    Task<StaffUserDto> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<StaffUserDto> UpdateUserAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default);
    Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct = default);
    Task<List<AuditLogDto>> GetAuditLogsAsync(Guid? userId, int take = 50, CancellationToken ct = default);
}
