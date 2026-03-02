using RestaurantPOS.Application.DTOs.Staff;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Exceptions;
using RestaurantPOS.Domain.Entities.Staff;
using RestaurantPOS.Domain.Interfaces;
using RestaurantPOS.Domain.Interfaces.Repositories;

namespace RestaurantPOS.Application.Services.Implementations;

public class StaffService : IStaffService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StaffService(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<StaffUserDto>> GetAllUsersAsync(CancellationToken ct = default)
    {
        var users = await _userRepository.GetAllAsync(ct);
        return users.Select(MapToDto).ToList();
    }

    public async Task<StaffUserDto> GetUserAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("User", id);
        return MapToDto(user);
    }

    public async Task<StaffUserDto> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var existing = await _userRepository.GetByUsernameAsync(request.Username, ct);
        if (existing is not null)
            throw new DomainException("DUPLICATE_USERNAME", "Username is already taken.");

        var user = new User
        {
            Username = request.Username,
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role
        };

        await _userRepository.AddAsync(user, ct);
        return MapToDto(user);
    }

    public async Task<StaffUserDto> UpdateUserAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("User", id);
        user.FullName = request.FullName;
        user.Email = request.Email;
        user.Phone = request.Phone;
        user.Role = request.Role;
        user.IsActive = request.IsActive;
        await _userRepository.UpdateAsync(user, ct);
        return MapToDto(user);
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct)
            ?? throw new EntityNotFoundException("User", userId);

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            throw new DomainException("INVALID_PASSWORD", "Current password is incorrect.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await _userRepository.UpdateAsync(user, ct);
    }

    public async Task<List<AuditLogDto>> GetAuditLogsAsync(Guid? userId, int take = 50, CancellationToken ct = default)
    {
        var logs = await _userRepository.GetAuditLogsAsync(userId, take, ct);
        return logs.Select(l => new AuditLogDto(
            l.Id, l.UserId, l.User?.FullName ?? string.Empty,
            l.Action, l.EntityType, l.EntityId, l.IpAddress, l.CreatedAt)).ToList();
    }

    private static StaffUserDto MapToDto(User u) => new(
        u.Id, u.Username, u.FullName, u.Email, u.Phone, u.Role, u.IsActive, u.LastLoginAt);
}
