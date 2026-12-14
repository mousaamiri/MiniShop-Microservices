using Identity.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();

        if (configuration.GetValue<bool>("Database:MigrateOnStartup"))
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
        }

        await SeedAdminAsync(scope.ServiceProvider, dbContext, configuration, cancellationToken);
    }

    private static async Task SeedAdminAsync(
        IServiceProvider services,
        IdentityDbContext dbContext,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var adminExists = await dbContext.Users.AnyAsync(user => user.Role == UserRole.Admin, cancellationToken);
        if (adminExists)
        {
            return;
        }

        var email = configuration["Seed:AdminEmail"];
        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var passwordHasher = services.GetRequiredService<IPasswordHasher<User>>();
        var timeProvider = services.GetRequiredService<TimeProvider>();

        var admin = new User
        {
            Id = Guid.CreateVersion7(),
            Email = email.Trim().ToLowerInvariant(),
            FullName = "Administrator",
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAtUtc = timeProvider.GetUtcNow().UtcDateTime,
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, password);

        dbContext.Users.Add(admin);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
