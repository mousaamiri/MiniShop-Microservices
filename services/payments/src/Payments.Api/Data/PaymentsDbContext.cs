using Microsoft.EntityFrameworkCore;
using Payments.Api.Entities;

namespace Payments.Api.Data;

public class PaymentsDbContext : DbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : base(options)
    {
    }

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var payment = modelBuilder.Entity<Payment>();

        payment.HasKey(x => x.Id);
        payment.Property(x => x.OrderId).IsRequired();
        payment.Property(x => x.UserId).IsRequired();
        payment.Property(x => x.Amount).HasPrecision(18, 2);
        payment.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        payment.Property(x => x.CreatedAtUtc).IsRequired();
        payment.Property(x => x.UpdatedAtUtc).IsRequired();

        payment.HasIndex(x => x.UserId);
        payment.HasIndex(x => x.OrderId);
    }
}
