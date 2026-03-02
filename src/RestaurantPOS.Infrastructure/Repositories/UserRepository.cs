using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.Staff;
using RestaurantPOS.Domain.Interfaces.Repositories;
using RestaurantPOS.Infrastructure.Data;

namespace RestaurantPOS.Infrastructure.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(u => u.Username == username, ct);

    public async Task<IReadOnlyList<User>> GetByRoleAsync(UserRole role, CancellationToken ct = default)
        => await DbSet.Where(u => u.Role == role && u.IsActive).ToListAsync(ct);

    public async Task<IReadOnlyList<AuditLog>> GetAuditLogsAsync(Guid? userId, int take = 50, CancellationToken ct = default)
    {
        var query = Context.AuditLogs.Include(a => a.User).AsQueryable();
        if (userId.HasValue)
            query = query.Where(a => a.UserId == userId.Value);
        return await query.OrderByDescending(a => a.CreatedAt).Take(take).ToListAsync(ct);
    }
}
