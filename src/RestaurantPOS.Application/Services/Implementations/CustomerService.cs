using RestaurantPOS.Application.DTOs.CRM;
using RestaurantPOS.Application.Services.Interfaces;
using RestaurantPOS.Domain.Common.Exceptions;
using RestaurantPOS.Domain.Entities.CRM;
using RestaurantPOS.Domain.Interfaces;
using RestaurantPOS.Domain.Interfaces.Repositories;

namespace RestaurantPOS.Application.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CustomerDto>> SearchCustomersAsync(string query, CancellationToken ct = default)
    {
        var customers = await _customerRepository.SearchAsync(query, ct);
        return customers.Select(MapToDto).ToList();
    }

    public async Task<CustomerDetailDto> GetCustomerAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await _customerRepository.GetWithLedgerAsync(id, ct)
            ?? throw new EntityNotFoundException("Customer", id);
        return new CustomerDetailDto(
            customer.Id, customer.Name, customer.Phone, customer.Email,
            customer.DateOfBirth, customer.Address, customer.Tier,
            customer.LoyaltyPoints, customer.TotalSpent, customer.VisitCount, customer.LastVisitAt,
            customer.LoyaltyTransactions.Select(t => new LoyaltyTransactionDto(
                t.Id, t.TransactionType, t.Points, t.BalanceAfter, t.Reason, t.CreatedAt)).ToList());
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken ct = default)
    {
        var existing = await _customerRepository.GetByPhoneAsync(request.Phone, ct);
        if (existing is not null)
            throw new DomainException("DUPLICATE_PHONE", "A customer with this phone number already exists.");

        var customer = new Customer
        {
            Name = request.Name, Phone = request.Phone,
            Email = request.Email, DateOfBirth = request.DateOfBirth, Address = request.Address
        };
        await _customerRepository.AddAsync(customer, ct);
        return MapToDto(customer);
    }

    public async Task<CustomerDto> UpdateCustomerAsync(Guid id, UpdateCustomerRequest request, CancellationToken ct = default)
    {
        var customer = await _customerRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("Customer", id);
        customer.Name = request.Name;
        customer.Email = request.Email;
        customer.DateOfBirth = request.DateOfBirth;
        customer.Address = request.Address;
        await _customerRepository.UpdateAsync(customer, ct);
        return MapToDto(customer);
    }

    public async Task AdjustPointsAsync(Guid customerId, AdjustPointsRequest request, Guid adjustedByUserId, CancellationToken ct = default)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId, ct)
            ?? throw new EntityNotFoundException("Customer", customerId);

        customer.AddPoints(request.Points);
        var transaction = new LoyaltyTransaction
        {
            CustomerId = customerId, TransactionType = "Adjustment",
            Points = request.Points, BalanceAfter = customer.LoyaltyPoints,
            Reason = request.Reason, AdjustedByUserId = adjustedByUserId
        };
        customer.LoyaltyTransactions.Add(transaction);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task EarnPointsAsync(Guid customerId, Guid orderId, decimal amount, CancellationToken ct = default)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId, ct);
        if (customer is null) return;

        var points = (int)(amount / 100); // 1 point per 100 spent
        customer.AddPoints(points);
        customer.TotalSpent += amount;
        customer.VisitCount++;
        customer.LastVisitAt = DateTime.UtcNow;

        var transaction = new LoyaltyTransaction
        {
            CustomerId = customerId, OrderId = orderId,
            TransactionType = "Earn", Points = points,
            BalanceAfter = customer.LoyaltyPoints
        };
        customer.LoyaltyTransactions.Add(transaction);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private static CustomerDto MapToDto(Customer c) => new(
        c.Id, c.Name, c.Phone, c.Email, c.DateOfBirth, c.Address,
        c.Tier, c.LoyaltyPoints, c.TotalSpent, c.VisitCount, c.LastVisitAt);
}
