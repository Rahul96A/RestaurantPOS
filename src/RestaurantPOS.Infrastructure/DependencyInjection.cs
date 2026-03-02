using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPOS.Domain.Interfaces;
using RestaurantPOS.Domain.Interfaces.Repositories;
using RestaurantPOS.Infrastructure.Data;
using RestaurantPOS.Infrastructure.Repositories;

namespace RestaurantPOS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration.GetValue("DatabaseProvider", "Sqlite");

        services.AddDbContext<AppDbContext>(options =>
        {
            if (provider == "SqlServer")
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("SqlServer"),
                    b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));
            }
            else
            {
                options.UseSqlite(
                    configuration.GetConnectionString("Sqlite") ?? "Data Source=restaurantpos.db",
                    b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));
            }
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Repositories
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IStockItemRepository, StockItemRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IKitchenRepository, KitchenRepository>();
        services.AddScoped<IOnlineOrderRepository, OnlineOrderRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
