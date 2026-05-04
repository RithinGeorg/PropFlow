using Microsoft.EntityFrameworkCore;
using PropFlow.Domain.Entities;

namespace PropFlow.Application.Abstractions;

public interface IApplicationDbContext
{
    DbSet<Property> Properties { get; }
    DbSet<Lease> Leases { get; }
    DbSet<MaintenanceRequest> MaintenanceRequests { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
