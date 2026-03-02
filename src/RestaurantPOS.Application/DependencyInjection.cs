using Microsoft.Extensions.DependencyInjection;
using RestaurantPOS.Application.Services.Implementations;
using RestaurantPOS.Application.Services.Interfaces;

namespace RestaurantPOS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IKitchenService, KitchenService>();
        services.AddScoped<IOnlineOrderService, OnlineOrderService>();
        services.AddScoped<IStaffService, StaffService>();
        return services;
    }
}
