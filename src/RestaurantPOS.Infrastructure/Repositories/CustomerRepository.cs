using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.CRM;
using RestaurantPOS.Domain.Interfaces.Repositories;
using RestaurantPOS.Infrastructure.Data;

namespace RestaurantPOS.Infrastructure.Repositories;

public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context) { }

    public async Task<Customer?> GetByPhoneAsync(string phone, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(c => c.Phone == phone, ct);

    public async Task<IReadOnlyList<Customer>> GetByTierAsync(LoyaltyTier tier, CancellationToken ct = default)
        => await DbSet.Where(c => c.Tier == tier).ToListAsync(ct);

    public async Task<IReadOnlyList<Customer>> SearchAsync(string query, CancellationToken ct = default)
        => await DbSet.Where(c => c.Name.Contains(query) || c.Phone.Contains(query) || (c.Email != null && c.Email.Contains(query)))
            .Take(50)
            .ToListAsync(ct);

    public async Task<Customer?> GetWithLedgerAsync(Guid id, CancellationToken ct = default)
        => await DbSet
            .Include(c => c.LoyaltyTransactions.OrderByDescending(t => t.CreatedAt).Take(100))
            .Include(c => c.Orders.OrderByDescending(o => o.CreatedAt).Take(20))
            .FirstOrDefaultAsync(c => c.Id == id, ct);
}
