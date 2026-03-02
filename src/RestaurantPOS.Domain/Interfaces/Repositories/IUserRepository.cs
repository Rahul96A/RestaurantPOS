using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Staff;

namespace RestaurantPOS.Domain.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetByRoleAsync(UserRole role, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLog>> GetAuditLogsAsync(Guid? userId, int take = 50, CancellationToken ct = default);
}
