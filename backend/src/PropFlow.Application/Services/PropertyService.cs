using Microsoft.EntityFrameworkCore;
using PropFlow.Application.Abstractions;
using PropFlow.Application.DTOs;
using PropFlow.Domain.Entities;
using PropFlow.Domain.Enums;

namespace PropFlow.Application.Services;

/// <summary>
/// Application service. Controllers call this class instead of talking directly to EF Core.
/// This keeps HTTP concerns away from the business workflow.
/// </summary>
public sealed class PropertyService : IPropertyService
{
    private readonly IApplicationDbContext _dbContext;

    public PropertyService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken)
    {
        // SQLite has limitations around some decimal aggregation translations.
        // For a demo-sized database, loading only the required rows is acceptable.
        // In production, this would normally become a database view or optimized projection.
        var properties = await _dbContext.Properties
            .AsNoTracking()
            .Include(p => p.MaintenanceRequests)
            .ToListAsync(cancellationToken);

        var total = properties.Count;
        var occupied = properties.Count(p => p.Status == PropertyStatus.Occupied);
        var openMaintenance = properties.Sum(p => p.MaintenanceRequests.Count(m => m.Status != MaintenanceStatus.Resolved));
        var averageRent = total == 0 ? 0 : properties.Average(p => p.WeeklyRent);

        return new DashboardDto(total, occupied, openMaintenance, Math.Round(averageRent, 2));
    }

    public async Task<IReadOnlyList<PropertyDto>> GetPropertiesAsync(CancellationToken cancellationToken)
    {
        var properties = await _dbContext.Properties
            .AsNoTracking()
            .Include(p => p.Leases)
            .Include(p => p.MaintenanceRequests)
            .OrderBy(p => p.Suburb)
            .ThenBy(p => p.Address)
            .ToListAsync(cancellationToken);

        return properties.Select(MapProperty).ToList();
    }

    public async Task<PropertyDto> CreatePropertyAsync(CreatePropertyRequest request, CancellationToken cancellationToken)
    {
        var property = Property.Create(
            request.Address,
            request.Suburb,
            request.State,
            request.PostCode,
            request.WeeklyRent);

        _dbContext.Properties.Add(property);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapProperty(property);
    }

    public async Task<MaintenanceRequestDto> RaiseMaintenanceRequestAsync(Guid propertyId, RaiseMaintenanceRequestRequest request, CancellationToken cancellationToken)
    {
        var property = await _dbContext.Properties
            .Include(p => p.MaintenanceRequests)
            .FirstOrDefaultAsync(p => p.Id == propertyId, cancellationToken);

        if (property is null)
            throw new InvalidOperationException("Property was not found.");

        if (!Enum.TryParse<MaintenancePriority>(request.Priority, ignoreCase: true, out var priority))
            throw new InvalidOperationException("Priority must be Low, Medium, High, or Urgent.");

        var maintenance = property.RaiseMaintenanceRequest(request.Summary, request.Description, priority);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapMaintenance(maintenance, property.Address);
    }

    public async Task<IReadOnlyList<MaintenanceRequestDto>> GetMaintenanceRequestsAsync(CancellationToken cancellationToken)
    {
        var properties = await _dbContext.Properties
            .AsNoTracking()
            .Include(p => p.MaintenanceRequests)
            .OrderBy(p => p.Address)
            .ToListAsync(cancellationToken);

        return properties
            .SelectMany(p => p.MaintenanceRequests.Select(m => MapMaintenance(m, p.Address)))
            .OrderByDescending(m => m.CreatedOnUtc)
            .ToList();
    }

    public async Task<MaintenanceRequestDto> AssignMaintenanceRequestAsync(Guid requestId, AssignMaintenanceRequestRequest request, CancellationToken cancellationToken)
    {
        var property = await _dbContext.Properties
            .Include(p => p.MaintenanceRequests)
            .FirstOrDefaultAsync(p => p.MaintenanceRequests.Any(m => m.Id == requestId), cancellationToken);

        if (property is null)
            throw new InvalidOperationException("Maintenance request was not found.");

        var maintenance = property.MaintenanceRequests.Single(m => m.Id == requestId);
        maintenance.Assign(request.Tradesperson);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapMaintenance(maintenance, property.Address);
    }

    public async Task<MaintenanceRequestDto> ResolveMaintenanceRequestAsync(Guid requestId, CancellationToken cancellationToken)
    {
        var property = await _dbContext.Properties
            .Include(p => p.MaintenanceRequests)
            .FirstOrDefaultAsync(p => p.MaintenanceRequests.Any(m => m.Id == requestId), cancellationToken);

        if (property is null)
            throw new InvalidOperationException("Maintenance request was not found.");

        var maintenance = property.MaintenanceRequests.Single(m => m.Id == requestId);
        maintenance.Resolve();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapMaintenance(maintenance, property.Address);
    }

    private static PropertyDto MapProperty(Property property)
    {
        return new PropertyDto(
            property.Id,
            property.Address,
            property.Suburb,
            property.State,
            property.PostCode,
            property.WeeklyRent,
            property.Status.ToString(),
            property.Leases.Count(l => l.Status == LeaseStatus.Active),
            property.MaintenanceRequests.Count(m => m.Status != MaintenanceStatus.Resolved));
    }

    private static MaintenanceRequestDto MapMaintenance(MaintenanceRequest request, string propertyAddress)
    {
        return new MaintenanceRequestDto(
            request.Id,
            request.PropertyId,
            propertyAddress,
            request.Summary,
            request.Description,
            request.Priority.ToString(),
            request.Status.ToString(),
            request.AssignedTo,
            request.CreatedOnUtc,
            request.ResolvedOnUtc);
    }
}
