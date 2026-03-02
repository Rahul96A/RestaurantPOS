using RestaurantPOS.Application.DTOs.CRM;

namespace RestaurantPOS.Application.Services.Interfaces;

public interface ICustomerService
{
    Task<List<CustomerDto>> SearchCustomersAsync(string query, CancellationToken ct = default);
    Task<CustomerDetailDto> GetCustomerAsync(Guid id, CancellationToken ct = default);
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken ct = default);
    Task<CustomerDto> UpdateCustomerAsync(Guid id, UpdateCustomerRequest request, CancellationToken ct = default);
    Task AdjustPointsAsync(Guid customerId, AdjustPointsRequest request, Guid adjustedByUserId, CancellationToken ct = default);
    Task EarnPointsAsync(Guid customerId, Guid orderId, decimal amount, CancellationToken ct = default);
}
