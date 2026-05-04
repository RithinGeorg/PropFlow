using PropFlow.Domain.Common;
using PropFlow.Domain.Enums;
using PropFlow.Domain.Events;

namespace PropFlow.Domain.Entities;

public sealed class Property : AggregateRoot
{
    private readonly List<Lease> _leases = new();
    private readonly List<MaintenanceRequest> _maintenanceRequests = new();

    private Property()
    {
        Address = string.Empty;
        Suburb = string.Empty;
        State = string.Empty;
        PostCode = string.Empty;
    }

    private Property(string address, string suburb, string state, string postCode, decimal weeklyRent)
    {
        Id = Guid.NewGuid();
        Address = address;
        Suburb = suburb;
        State = state;
        PostCode = postCode;
        WeeklyRent = weeklyRent;
        Status = PropertyStatus.Available;

        RaiseDomainEvent(new PropertyCreatedDomainEvent(Id, Address, DateTime.UtcNow));
    }

    public string Address { get; private set; }
    public string Suburb { get; private set; }
    public string State { get; private set; }
    public string PostCode { get; private set; }
    public decimal WeeklyRent { get; private set; }
    public PropertyStatus Status { get; private set; }

    public IReadOnlyCollection<Lease> Leases => _leases.AsReadOnly();
    public IReadOnlyCollection<MaintenanceRequest> MaintenanceRequests => _maintenanceRequests.AsReadOnly();

    public static Property Create(string address, string suburb, string state, string postCode, decimal weeklyRent)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address is required.", nameof(address));

        if (string.IsNullOrWhiteSpace(suburb))
            throw new ArgumentException("Suburb is required.", nameof(suburb));

        if (string.IsNullOrWhiteSpace(state))
            throw new ArgumentException("State is required.", nameof(state));

        if (string.IsNullOrWhiteSpace(postCode))
            throw new ArgumentException("Post code is required.", nameof(postCode));

        if (weeklyRent <= 0)
            throw new ArgumentOutOfRangeException(nameof(weeklyRent), "Weekly rent must be greater than zero.");

        return new Property(address.Trim(), suburb.Trim(), state.Trim(), postCode.Trim(), weeklyRent);
    }

    public Lease StartLease(string tenantName, DateTime startDate, DateTime? endDate, decimal weeklyRent)
    {
        if (_leases.Any(l => l.Status == LeaseStatus.Active))
            throw new InvalidOperationException("This property already has an active lease.");

        var lease = Lease.Create(Id, tenantName, startDate, endDate, weeklyRent);
        _leases.Add(lease);
        Status = PropertyStatus.Occupied;
        WeeklyRent = weeklyRent;
        return lease;
    }

    public MaintenanceRequest RaiseMaintenanceRequest(string summary, string description, MaintenancePriority priority)
    {
        var request = MaintenanceRequest.Create(Id, summary, description, priority);
        _maintenanceRequests.Add(request);

        RaiseDomainEvent(new MaintenanceRequestRaisedDomainEvent(Id, request.Id, request.Summary, DateTime.UtcNow));
        return request;
    }

    public void Archive()
    {
        if (_maintenanceRequests.Any(r => r.Status != MaintenanceStatus.Resolved))
            throw new InvalidOperationException("Cannot archive a property with unresolved maintenance requests.");

        Status = PropertyStatus.Archived;
    }
}
