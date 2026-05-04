using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PropFlow.Application.Abstractions;
using PropFlow.Domain.Common;
using PropFlow.Domain.Entities;
using PropFlow.Infrastructure.Outbox;

namespace PropFlow.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Lease> Leases => Set<Lease>();
    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Property>(builder =>
        {
            builder.ToTable("Properties");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Address).HasMaxLength(200).IsRequired();
            builder.Property(p => p.Suburb).HasMaxLength(100).IsRequired();
            builder.Property(p => p.State).HasMaxLength(20).IsRequired();
            builder.Property(p => p.PostCode).HasMaxLength(12).IsRequired();
            builder.Property(p => p.WeeklyRent).HasPrecision(18, 2);
            builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(40);

            // Correct mapping for the private backing fields. This avoids the EF error:
            // "The member 'Property._leases' cannot use field '_leases' because it is already used by 'Property.Leases'."
            builder.HasMany(p => p.Leases)
                .WithOne()
                .HasForeignKey(l => l.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(p => p.Leases)
                .HasField("_leases")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(p => p.MaintenanceRequests)
                .WithOne()
                .HasForeignKey(m => m.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(p => p.MaintenanceRequests)
                .HasField("_maintenanceRequests")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Ignore(p => p.DomainEvents);
        });

        modelBuilder.Entity<Lease>(builder =>
        {
            builder.ToTable("Leases");
            builder.HasKey(l => l.Id);
            builder.Property(l => l.TenantName).HasMaxLength(150).IsRequired();
            builder.Property(l => l.WeeklyRent).HasPrecision(18, 2);
            builder.Property(l => l.Status).HasConversion<string>().HasMaxLength(40);
            builder.HasIndex(l => l.PropertyId);
        });

        modelBuilder.Entity<MaintenanceRequest>(builder =>
        {
            builder.ToTable("MaintenanceRequests");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Summary).HasMaxLength(150).IsRequired();
            builder.Property(m => m.Description).HasMaxLength(2000).IsRequired();
            builder.Property(m => m.Priority).HasConversion<string>().HasMaxLength(40);
            builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(40);
            builder.Property(m => m.AssignedTo).HasMaxLength(100);
            builder.HasIndex(m => m.PropertyId);
            builder.HasIndex(m => m.Status);
        });

        modelBuilder.Entity<OutboxMessage>(builder =>
        {
            builder.ToTable("OutboxMessages");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Type).HasMaxLength(500).IsRequired();
            builder.Property(o => o.Content).IsRequired();
            builder.Property(o => o.OccurredOnUtc).IsRequired();
            builder.HasIndex(o => o.ProcessedOnUtc);
            builder.HasIndex(o => o.OccurredOnUtc);
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = ChangeTracker
            .Entries<AggregateRoot>()
            .SelectMany(entry => entry.Entity.DomainEvents)
            .ToList();

        foreach (var domainEvent in domainEvents)
        {
            var outboxMessage = new OutboxMessage(
                domainEvent.GetType().Name,
                JsonSerializer.Serialize(domainEvent, domainEvent.GetType()));

            OutboxMessages.Add(outboxMessage);
        }

        var result = await base.SaveChangesAsync(cancellationToken);

        foreach (var entry in ChangeTracker.Entries<AggregateRoot>())
        {
            entry.Entity.ClearDomainEvents();
        }

        return result;
    }
}
