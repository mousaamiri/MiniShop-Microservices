using Microsoft.EntityFrameworkCore;

namespace Payments.Api.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var migrateOnStartup = configuration.GetValue<bool>("Database:MigrateOnStartup");
        if (!migrateOnStartup)
        {
            return;
        }

        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}
