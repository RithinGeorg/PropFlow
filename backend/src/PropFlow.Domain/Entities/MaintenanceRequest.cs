using PropFlow.Domain.Enums;

namespace PropFlow.Domain.Entities;

public sealed class MaintenanceRequest
{
    private MaintenanceRequest()
    {
        Summary = string.Empty;
        Description = string.Empty;
    }

    private MaintenanceRequest(Guid propertyId, string summary, string description, MaintenancePriority priority)
    {
        Id = Guid.NewGuid();
        PropertyId = propertyId;
        Summary = summary;
        Description = description;
        Priority = priority;
        Status = MaintenanceStatus.Open;
        CreatedOnUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid PropertyId { get; private set; }
    public string Summary { get; private set; }
    public string Description { get; private set; }
    public MaintenancePriority Priority { get; private set; }
    public MaintenanceStatus Status { get; private set; }
    public string? AssignedTo { get; private set; }
    public DateTime CreatedOnUtc { get; private set; }
    public DateTime? ResolvedOnUtc { get; private set; }

    public static MaintenanceRequest Create(Guid propertyId, string summary, string description, MaintenancePriority priority)
    {
        if (propertyId == Guid.Empty)
            throw new ArgumentException("Property id is required.", nameof(propertyId));

        if (string.IsNullOrWhiteSpace(summary))
            throw new ArgumentException("Summary is required.", nameof(summary));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));

        return new MaintenanceRequest(propertyId, summary.Trim(), description.Trim(), priority);
    }

    public void Assign(string tradesperson)
    {
        if (Status == MaintenanceStatus.Resolved)
            throw new InvalidOperationException("Resolved requests cannot be assigned.");

        if (string.IsNullOrWhiteSpace(tradesperson))
            throw new ArgumentException("Tradesperson name is required.", nameof(tradesperson));

        AssignedTo = tradesperson.Trim();
        Status = MaintenanceStatus.Assigned;
    }

    public void Resolve()
    {
        if (Status == MaintenanceStatus.Resolved)
            return;

        Status = MaintenanceStatus.Resolved;
        ResolvedOnUtc = DateTime.UtcNow;
    }
}
