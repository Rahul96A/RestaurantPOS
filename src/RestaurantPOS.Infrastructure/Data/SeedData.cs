using RestaurantPOS.Domain.Common.Enums;
using RestaurantPOS.Domain.Entities.CRM;
using RestaurantPOS.Domain.Entities.Inventory;
using RestaurantPOS.Domain.Entities.Menu;
using RestaurantPOS.Domain.Entities.Staff;

namespace RestaurantPOS.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Users.Any()) return;

        // Admin user (password: Admin@123)
        var admin = new User
        {
            Username = "admin",
            FullName = "System Admin",
            Email = "admin@restaurant.com",
            Phone = "9999999999",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin
        };

        var manager = new User
        {
            Username = "manager",
            FullName = "Restaurant Manager",
            Email = "manager@restaurant.com",
            Phone = "9999999998",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager@123"),
            Role = UserRole.Manager
        };

        var cashier = new User
        {
            Username = "cashier",
            FullName = "Front Desk Cashier",
            Email = "cashier@restaurant.com",
            Phone = "9999999997",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Cashier@123"),
            Role = UserRole.Cashier
        };

        var kitchenUser = new User
        {
            Username = "kitchen",
            FullName = "Kitchen Display",
            Email = "kitchen@restaurant.com",
            Phone = "9999999996",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Kitchen@123"),
            Role = UserRole.Kitchen
        };

        context.Users.AddRange(admin, manager, cashier, kitchenUser);

        // Categories
        var starters = new Category { Name = "Starters", SortOrder = 1 };
        var mains = new Category { Name = "Main Course", SortOrder = 2 };
        var breads = new Category { Name = "Breads", SortOrder = 3 };
        var beverages = new Category { Name = "Beverages", SortOrder = 4 };
        var desserts = new Category { Name = "Desserts", SortOrder = 5 };

        context.Categories.AddRange(starters, mains, breads, beverages, desserts);

        // Menu Items
        var items = new List<MenuItem>
        {
            new() { CategoryId = starters.Id, Name = "Paneer Tikka", Sku = "STR-001", Price = 280, TaxRate = 5, IsVeg = true, KitchenStation = "Tandoor", PreparationTimeMinutes = 15 },
            new() { CategoryId = starters.Id, Name = "Chicken Tikka", Sku = "STR-002", Price = 320, TaxRate = 5, IsVeg = false, KitchenStation = "Tandoor", PreparationTimeMinutes = 18 },
            new() { CategoryId = starters.Id, Name = "Veg Spring Roll", Sku = "STR-003", Price = 220, TaxRate = 5, IsVeg = true, KitchenStation = "Chinese", PreparationTimeMinutes = 12 },
            new() { CategoryId = mains.Id, Name = "Butter Chicken", Sku = "MN-001", Price = 380, TaxRate = 5, IsVeg = false, KitchenStation = "Main Kitchen", PreparationTimeMinutes = 20 },
            new() { CategoryId = mains.Id, Name = "Dal Makhani", Sku = "MN-002", Price = 260, TaxRate = 5, IsVeg = true, KitchenStation = "Main Kitchen", PreparationTimeMinutes = 25 },
            new() { CategoryId = mains.Id, Name = "Palak Paneer", Sku = "MN-003", Price = 280, TaxRate = 5, IsVeg = true, KitchenStation = "Main Kitchen", PreparationTimeMinutes = 18 },
            new() { CategoryId = mains.Id, Name = "Fish Curry", Sku = "MN-004", Price = 420, TaxRate = 5, IsVeg = false, KitchenStation = "Main Kitchen", PreparationTimeMinutes = 22 },
            new() { CategoryId = breads.Id, Name = "Butter Naan", Sku = "BR-001", Price = 60, TaxRate = 5, IsVeg = true, KitchenStation = "Tandoor", PreparationTimeMinutes = 8 },
            new() { CategoryId = breads.Id, Name = "Garlic Naan", Sku = "BR-002", Price = 80, TaxRate = 5, IsVeg = true, KitchenStation = "Tandoor", PreparationTimeMinutes = 8 },
            new() { CategoryId = breads.Id, Name = "Tandoori Roti", Sku = "BR-003", Price = 40, TaxRate = 5, IsVeg = true, KitchenStation = "Tandoor", PreparationTimeMinutes = 6 },
            new() { CategoryId = beverages.Id, Name = "Masala Chai", Sku = "BV-001", Price = 50, TaxRate = 5, IsVeg = true, KitchenStation = "Bar", PreparationTimeMinutes = 5 },
            new() { CategoryId = beverages.Id, Name = "Fresh Lime Soda", Sku = "BV-002", Price = 80, TaxRate = 5, IsVeg = true, KitchenStation = "Bar", PreparationTimeMinutes = 3 },
            new() { CategoryId = beverages.Id, Name = "Mango Lassi", Sku = "BV-003", Price = 120, TaxRate = 5, IsVeg = true, KitchenStation = "Bar", PreparationTimeMinutes = 5 },
            new() { CategoryId = desserts.Id, Name = "Gulab Jamun", Sku = "DS-001", Price = 120, TaxRate = 5, IsVeg = true, KitchenStation = "Main Kitchen", PreparationTimeMinutes = 5 },
            new() { CategoryId = desserts.Id, Name = "Rasmalai", Sku = "DS-002", Price = 150, TaxRate = 5, IsVeg = true, KitchenStation = "Main Kitchen", PreparationTimeMinutes = 5 },
        };
        context.MenuItems.AddRange(items);

        // Suppliers
        var supplier1 = new Supplier { Name = "Fresh Farms Ltd", ContactPerson = "Rajesh Kumar", Email = "rajesh@freshfarms.com", Phone = "9876543210", GstNumber = "27AABCT1234F1ZH" };
        var supplier2 = new Supplier { Name = "Spice World", ContactPerson = "Priya Sharma", Email = "priya@spiceworld.com", Phone = "9876543211", GstNumber = "27AABCT5678G1ZI" };
        context.Suppliers.AddRange(supplier1, supplier2);

        // Stock Items
        var stockItems = new List<StockItem>
        {
            new() { Name = "Paneer", Sku = "INV-001", Unit = "kg", CurrentStock = 20, MinimumStock = 5, CostPerUnit = 320, SupplierId = supplier1.Id },
            new() { Name = "Chicken", Sku = "INV-002", Unit = "kg", CurrentStock = 15, MinimumStock = 5, CostPerUnit = 280, SupplierId = supplier1.Id },
            new() { Name = "Flour (Maida)", Sku = "INV-003", Unit = "kg", CurrentStock = 50, MinimumStock = 10, CostPerUnit = 45, SupplierId = supplier2.Id },
            new() { Name = "Butter", Sku = "INV-004", Unit = "kg", CurrentStock = 10, MinimumStock = 3, CostPerUnit = 480, SupplierId = supplier1.Id },
            new() { Name = "Cream", Sku = "INV-005", Unit = "ltr", CurrentStock = 8, MinimumStock = 2, CostPerUnit = 360, SupplierId = supplier1.Id },
            new() { Name = "Tomato", Sku = "INV-006", Unit = "kg", CurrentStock = 25, MinimumStock = 8, CostPerUnit = 40, SupplierId = supplier1.Id },
            new() { Name = "Onion", Sku = "INV-007", Unit = "kg", CurrentStock = 30, MinimumStock = 10, CostPerUnit = 35, SupplierId = supplier1.Id },
            new() { Name = "Garam Masala", Sku = "INV-008", Unit = "kg", CurrentStock = 5, MinimumStock = 1, CostPerUnit = 800, SupplierId = supplier2.Id },
            new() { Name = "Sugar", Sku = "INV-009", Unit = "kg", CurrentStock = 20, MinimumStock = 5, CostPerUnit = 50, SupplierId = supplier2.Id },
            new() { Name = "Milk", Sku = "INV-010", Unit = "ltr", CurrentStock = 30, MinimumStock = 10, CostPerUnit = 60, SupplierId = supplier1.Id },
        };
        context.StockItems.AddRange(stockItems);

        // Customers
        var customers = new List<Customer>
        {
            new() { Name = "Amit Patel", Phone = "9876500001", Email = "amit@email.com", Tier = LoyaltyTier.Gold, LoyaltyPoints = 1200, TotalSpent = 56000, VisitCount = 45 },
            new() { Name = "Sneha Reddy", Phone = "9876500002", Email = "sneha@email.com", Tier = LoyaltyTier.Silver, LoyaltyPoints = 450, TotalSpent = 28000, VisitCount = 22 },
            new() { Name = "Vikram Singh", Phone = "9876500003", Email = "vikram@email.com", Tier = LoyaltyTier.Platinum, LoyaltyPoints = 3200, TotalSpent = 120000, VisitCount = 85 },
        };
        context.Customers.AddRange(customers);

        // Modifier Groups
        var spiceLevel = new ModifierGroup { Name = "Spice Level", MinSelection = 0, MaxSelection = 1, IsRequired = false };
        spiceLevel.Modifiers.Add(new Modifier { Name = "Mild", PriceAdjustment = 0, SortOrder = 1 });
        spiceLevel.Modifiers.Add(new Modifier { Name = "Medium", PriceAdjustment = 0, IsDefault = true, SortOrder = 2 });
        spiceLevel.Modifiers.Add(new Modifier { Name = "Hot", PriceAdjustment = 0, SortOrder = 3 });
        spiceLevel.Modifiers.Add(new Modifier { Name = "Extra Hot", PriceAdjustment = 20, SortOrder = 4 });
        context.ModifierGroups.Add(spiceLevel);

        var extras = new ModifierGroup { Name = "Add-Ons", MinSelection = 0, MaxSelection = 3, IsRequired = false };
        extras.Modifiers.Add(new Modifier { Name = "Extra Cheese", PriceAdjustment = 50, SortOrder = 1 });
        extras.Modifiers.Add(new Modifier { Name = "Extra Butter", PriceAdjustment = 30, SortOrder = 2 });
        extras.Modifiers.Add(new Modifier { Name = "Raita", PriceAdjustment = 40, SortOrder = 3 });
        context.ModifierGroups.Add(extras);

        await context.SaveChangesAsync();
    }
}
