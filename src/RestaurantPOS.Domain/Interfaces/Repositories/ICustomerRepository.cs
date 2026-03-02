using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.CRM;

namespace RestaurantPOS.Domain.Interfaces.Repositories;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByPhoneAsync(string phone, CancellationToken ct = default);
    Task<IReadOnlyList<Customer>> GetByTierAsync(LoyaltyTier tier, CancellationToken ct = default);
    Task<IReadOnlyList<Customer>> SearchAsync(string query, CancellationToken ct = default);
    Task<Customer?> GetWithLedgerAsync(Guid id, CancellationToken ct = default);
}
