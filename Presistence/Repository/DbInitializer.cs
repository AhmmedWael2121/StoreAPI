using Microsoft.EntityFrameworkCore;
using Store.Domain.Contracts;
using Store.Domain.Entities.Products;
using Persistence.Data.Context;
using System.Text.Json;
using Store.Persistence.Identity.Context;
using Microsoft.AspNetCore.Identity;
using Store.Domain.Entities.Identities;
using Store.Domain.Entities.Orders;

namespace Persistence.Repository
{
    public class DbInitializer(
        StoreDbContext _dbContext,
        IdentityStoreDbContext _identity,
        RoleManager<IdentityRole> _roleManager,
        UserManager<AppUser> _userManager
        ) : IDbInitializer
    {

        public async Task InitializeAsync()
        {
            try
            {
                // Apply pending migrations (properly awaited)
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }

                // Get dynamic path to the DataSeeding folder
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataSeeding");

                // Seed Product Brands
                if (!await _dbContext.ProductBrands.AnyAsync())
                {
                    var brandData = await File.ReadAllTextAsync(Path.Combine(path, "brands.json"));
                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandData);
                    if (brands is not null && brands.Count > 0)
                    {
                        await _dbContext.ProductBrands.AddRangeAsync(brands);
                        await _dbContext.SaveChangesAsync(); // Save after each seeding
                    }
                }

                // Seed Product Types
                if (!await _dbContext.ProductTypes.AnyAsync())
                {
                    var typesData = await File.ReadAllTextAsync(Path.Combine(path, "types.json"));
                    var types = JsonSerializer.Deserialize<List<ProductType>>(typesData);
                    if (types is not null && types.Count > 0)
                    {
                        await _dbContext.ProductTypes.AddRangeAsync(types);
                        await _dbContext.SaveChangesAsync(); // Save after each seeding
                    }
                }

                // Seed Products
                if (!await _dbContext.Products.AnyAsync())
                {
                    var productData = await File.ReadAllTextAsync(Path.Combine(path, "products.json"));
                    var products = JsonSerializer.Deserialize<List<Product>>(productData);
                    if (products is not null && products.Count > 0)
                    {
                        await _dbContext.Products.AddRangeAsync(products);
                        await _dbContext.SaveChangesAsync(); // Save after each seeding
                    }
                }
                // Seed Delivery Methods
                if (!await _dbContext.DeliveryMethods.AnyAsync())
                {
                    var deliveryData = await File.ReadAllTextAsync(Path.Combine(path, "delivery.json"));
                    var deliveries = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliveryData);
                    if (deliveries is not null && deliveries.Count > 0)
                    {
                        await _dbContext.DeliveryMethods.AddRangeAsync(deliveries);
                        await _dbContext.SaveChangesAsync(); // Save after each seeding
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception or rethrow
                throw new Exception($"An error occurred while initializing the database: {ex.Message}", ex);
            }
        }

        public async Task InitializeIdentityAsync()
        {
            try
            {
                var pendingMigrations = await _identity.Database.GetPendingMigrationsAsync();
                if (!pendingMigrations.Any())
                {
                    await _identity.Database.MigrateAsync();
                }
                if (!_identity.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole() { Name = "Admin" });
                    await _roleManager.CreateAsync(new IdentityRole() { Name = "SuperAdmin" });
                }
                if (!_identity.Users.Any())
                {
                    var superAdmin = new AppUser()
                    {
                        UserName = "SuperAdmin",
                        Email = "SuperAdmin@gmail.com",
                        DisplayName = "Super Admin",
                        PhoneNumber = "1234567890",
                    };
                    var admin = new AppUser()
                    {
                        UserName = "Admin",
                        Email = "Admin@gmail.com",
                        DisplayName = "Admin",
                        PhoneNumber = "1234567890",
                    };

                    // Create users with passwords
                    await _userManager.CreateAsync(superAdmin, "P@ssW0rd");
                    await _userManager.CreateAsync(admin, "P@ssW0rd");
                    
                    // Assign roles to users
                    await _userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                    await _userManager.AddToRoleAsync(admin, "Admin");
                }
            }
            catch (Exception ex)
            {
                // Log the exception or rethrow
                throw new Exception($"An error occurred while initializing the identity database: {ex.Message}", ex);
            }

        }
    }
}