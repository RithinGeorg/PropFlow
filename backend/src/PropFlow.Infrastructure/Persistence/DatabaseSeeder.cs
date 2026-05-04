using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PropFlow.Domain.Entities;
using PropFlow.Domain.Enums;

namespace PropFlow.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await dbContext.Database.EnsureCreatedAsync();

        if (await dbContext.Properties.AnyAsync())
            return;

        var property1 = Property.Create("12 Ocean View Avenue", "Burleigh Heads", "QLD", "4220", 720);
        property1.StartLease("Ava Williams", DateTime.UtcNow.AddMonths(-6), DateTime.UtcNow.AddMonths(6), 720);
        property1.RaiseMaintenanceRequest(
            "Air conditioner leaking",
            "Tenant reported water dripping from the living room air conditioner.",
            MaintenancePriority.High);

        var property2 = Property.Create("45 Lake Street", "Varsity Lakes", "QLD", "4227", 650);
        property2.StartLease("Noah Brown", DateTime.UtcNow.AddMonths(-2), DateTime.UtcNow.AddMonths(10), 650);

        var property3 = Property.Create("8 Smith Lane", "Robina", "QLD", "4226", 590);
        property3.RaiseMaintenanceRequest(
            "Fence panel loose",
            "Owner noticed a loose fence panel after heavy wind.",
            MaintenancePriority.Medium);

        dbContext.Properties.AddRange(property1, property2, property3);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Seeded PropFlow demo database with {Count} properties.", 3);
    }
}
