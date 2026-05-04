using PropFlow.Domain.Enums;

namespace PropFlow.Domain.Entities;

public sealed class Lease
{
    private Lease()
    {
        TenantName = string.Empty;
    }

    private Lease(Guid propertyId, string tenantName, DateTime startDate, DateTime? endDate, decimal weeklyRent)
    {
        Id = Guid.NewGuid();
        PropertyId = propertyId;
        TenantName = tenantName;
        StartDate = startDate;
        EndDate = endDate;
        WeeklyRent = weeklyRent;
        Status = LeaseStatus.Active;
    }

    public Guid Id { get; private set; }
    public Guid PropertyId { get; private set; }
    public string TenantName { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public decimal WeeklyRent { get; private set; }
    public LeaseStatus Status { get; private set; }

    public static Lease Create(Guid propertyId, string tenantName, DateTime startDate, DateTime? endDate, decimal weeklyRent)
    {
        if (propertyId == Guid.Empty)
            throw new ArgumentException("Property id is required.", nameof(propertyId));

        if (string.IsNullOrWhiteSpace(tenantName))
            throw new ArgumentException("Tenant name is required.", nameof(tenantName));

        if (weeklyRent <= 0)
            throw new ArgumentOutOfRangeException(nameof(weeklyRent), "Weekly rent must be greater than zero.");

        return new Lease(propertyId, tenantName.Trim(), startDate, endDate, weeklyRent);
    }

    public void End(DateTime endDate)
    {
        if (endDate < StartDate)
            throw new InvalidOperationException("Lease end date cannot be before the start date.");

        EndDate = endDate;
        Status = LeaseStatus.Ended;
    }
}
